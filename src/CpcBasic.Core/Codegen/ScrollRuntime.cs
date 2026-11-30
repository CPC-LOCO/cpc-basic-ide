// Copyright (C) 2026 RetroPoke
// Ce module fait partie de CPC BASIC IDE.
// Il est publié sous la licence publique générale GNU, version 3, avec l'exception
// de liaison pour la bibliothèque d'exécution décrite dans docs/RUNTIME-EXCEPTION.md.
// Voir aussi le fichier LICENSE.

using CpcBasic.Core.Assembly;

namespace CpcBasic.Core.Codegen;

/// <summary>
/// SCROLL x, y, largeur, hauteur, dx, dy [, boucle] (D232, forme choisie avec l'utilisateur) : une zone de l'écran
/// défile de dx points (négatif : vers la gauche) et dy points (négatif : vers le haut), en points du MODE, coin en haut
/// à gauche comme BOX et SPRITE. La zone est arrondie aux octets entiers de l'écran (2, 4 ou 8 points selon le MODE) et
/// coupée aux bords de l'écran. boucle 0 : la bande qui apparaît prend le papier graphique (GRAPHICS PAPER) ; 1 : ce qui
/// sort d'un côté revient de l'autre.
/// Attente : chaque SCROLL du programme a sa case (rt_sc_PSITE = son adresse) avec le temps (TIME) de son dernier
/// passage ; s'il a déjà servi pendant l'image en cours (moins de 6 tops de 1/300 s), il attend l'image suivante
/// (MC WAIT FLYBACK). Deux SCROLL différents dans la même boucle bougent donc dans la même image.
/// Écran du CPC sans décalage (&amp;C000, comme les sprites, D198), lu avec la ROM du haut débranchée. Lignes : rotation par cycles avec une ligne gardée ;
/// colonnes : octets entiers recopiés, puis le reste point par point (1, 3 ou 7 passages au plus).
/// </summary>
public static class ScrollRuntime
{
    public const string EntryLabel = "rt_sc_SCROLL";
    public const string XLabel = "rt_sc_PX", YLabel = "rt_sc_PY", WidthLabel = "rt_sc_PW", HeightLabel = "rt_sc_PH";
    public const string DxLabel = "rt_sc_PDX", DyLabel = "rt_sc_PDY", LoopLabel = "rt_sc_PLOOP", SiteLabel = "rt_sc_PSITE";

    const string Source = """
                ; ---------- SCROLL (D232) ----------
        SCROLL: LD HL,(PSITE)           ; attente : ce SCROLL a-t-il déjà servi pendant cette image ?
                PUSH HL
                CALL &BD0D              ; KL TIME PLEASE : HL = temps (1/300 s)
                POP DE
                PUSH HL
                EX DE,HL
                LD E,(HL)
                INC HL
                LD D,(HL)
                POP HL
                PUSH HL
                OR A
                SBC HL,DE
                LD DE,6
                OR A
                SBC HL,DE
                POP HL
                JR NC,NOWAIT
                CALL &BD19              ; MC WAIT FLYBACK : l'image suivante
                CALL &BD0D
        NOWAIT: EX DE,HL
                LD HL,(PSITE)
                LD (HL),E
                INC HL
                LD (HL),D
                CALL &B903              ; KL U ROM DISABLE : lire l'écran, pas la ROM du BASIC (comme les sprites)
                PUSH AF
                CALL BODY
                POP AF
                JP &B90C                ; KL ROM RESTORE
        BODY:   CALL GEOM
                RET C                   ; zone hors de l'écran
                CALL &BBE7              ; GRA GET PAPER
                CALL &BC2C              ; SCR INK ENCODE : l'octet du papier
                LD (VFILL),A
                CALL VERT
                JP HORZ
                ; ---- la zone dans l'écran : VXB0, VNB (octets), VY0, VROWS ; retenue : rien à faire ----
        GEOM:   CALL &BC11              ; SCR GET MODE
                LD (VMODE),A
                INC A
                LD (VL2),A              ; décalage : 1, 2 ou 3 (2, 4 ou 8 points par octet)
                LD HL,160
                LD A,(VMODE)
                OR A
                JR Z,G1
                LD B,A
        G0:     ADD HL,HL
                DJNZ G0
        G1:     LD (VMAXX),HL
                LD HL,(PW)
                BIT 7,H
                SCF
                RET NZ
                LD A,H
                OR L
                SCF
                RET Z
                LD DE,(PX)
                ADD HL,DE               ; x1 = x + largeur
                BIT 7,H
                SCF
                RET NZ
                LD A,H
                OR L
                SCF
                RET Z
                LD DE,(VMAXX)
                PUSH HL
                OR A
                SBC HL,DE
                POP HL
                JR C,G2
                EX DE,HL
        G2:     DEC HL                  ; dernier point
                CALL SHR
                LD A,L
                LD (VXB1),A
                LD HL,(PX)
                BIT 7,H
                JR Z,G3
                LD HL,0
        G3:     LD DE,(VMAXX)
                PUSH HL
                OR A
                SBC HL,DE
                POP HL
                CCF
                RET C                   ; x au-delà de l'écran
                CALL SHR
                LD A,L
                LD (VXB0),A
                LD B,A
                LD A,(VXB1)
                SUB B
                INC A
                LD (VNB),A
                LD L,A
                LD H,0
                LD (VNBW),HL
                LD HL,(PH)              ; lignes
                BIT 7,H
                SCF
                RET NZ
                LD A,H
                OR L
                SCF
                RET Z
                LD DE,(PY)
                ADD HL,DE               ; y1 = y + hauteur
                BIT 7,H
                SCF
                RET NZ
                LD A,H
                OR L
                SCF
                RET Z
                LD DE,200
                PUSH HL
                OR A
                SBC HL,DE
                POP HL
                JR C,G4
                EX DE,HL
        G4:     LD A,L                  ; y1 (1 à 200)
                LD (VY1),A
                LD HL,(PY)
                BIT 7,H
                JR Z,G5
                LD HL,0
        G5:     LD A,H
                OR A
                SCF
                RET NZ
                LD A,L
                CP 200
                CCF
                RET C                   ; y au-delà de l'écran
                LD (VY0),A
                LD B,A
                LD A,(VY1)
                SUB B
                LD (VROWS),A
                OR A                    ; pas de retenue : la zone est là
                RET
                ; HL = HL >> VL2
        SHR:    LD A,(VL2)
                LD B,A
        SHR1:   SRL H
                RR L
                DJNZ SHR1
                RET
                ; HL = |HL|, A = 1 si HL était positif, 0 sinon
        ABS:    BIT 7,H
                LD A,1
                RET Z
                LD A,L
                CPL
                LD L,A
                LD A,H
                CPL
                LD H,A
                INC HL
                XOR A
                RET
                ; HL = HL modulo DE (DE > 0)
        MODU:   OR A
                SBC HL,DE
                JR NC,MODU
                ADD HL,DE
                RET
                ; HL = adresse de la ligne A de la zone (comptée depuis le haut de la zone), à son premier octet
        ROWAT:  LD HL,VY0
                ADD A,(HL)
                LD L,A                  ; adresse : &C000 + (y and 7) x &800 + (y / 8) x 80 + octet
                AND 7
                ADD A,A
                ADD A,A
                ADD A,A
                ADD A,&C0
                LD D,A
                LD A,(VXB0)
                LD E,A
                LD A,L
                AND &F8
                LD L,A
                LD H,0
                ADD HL,HL
                LD B,H
                LD C,L
                ADD HL,HL
                ADD HL,HL
                ADD HL,BC
                ADD HL,DE
                RET
                ; A = première ligne, C = nombre de lignes : remplies de papier
        FILLR:  PUSH AF
                PUSH BC
                CALL ROWAT
                LD A,(VNB)
                LD B,A
                LD A,(VFILL)
        FILLR1: LD (HL),A
                INC HL
                DJNZ FILLR1
                POP BC
                POP AF
                INC A
                DEC C
                JR NZ,FILLR
                RET
                ; ligne A de la zone vers la ligne C
        COPYR:  PUSH BC
                CALL ROWAT
                POP BC
                PUSH HL
                LD A,C
                CALL ROWAT
                EX DE,HL
                POP HL
                LD BC,(VNBW)
                LDIR
                RET
                ; ---- les lignes : dy ----
        VERT:   LD HL,(PDY)
                LD A,H
                OR L
                RET Z
                CALL ABS
                LD (VDIR),A             ; 0 : vers le haut, 1 : vers le bas
                LD A,(VROWS)
                LD E,A
                LD D,0
                PUSH HL
                OR A
                SBC HL,DE
                POP HL
                JR C,V1
                LD A,(PLOOP)            ; plus que la hauteur
                OR A
                JR Z,VALL
                CALL MODU
                LD A,H
                OR L
                RET Z
        V1:     LD A,L
                LD (VK),A
                LD B,A
                LD A,(VDIR)
                OR A
                LD A,B
                JR Z,V2
                LD A,(VROWS)            ; vers le bas de k = vers le haut de hauteur - k
                SUB B
        V2:     LD (VROT),A
                CALL VROTAT
                LD A,(PLOOP)
                OR A
                RET NZ
                LD A,(VK)               ; la bande qui apparaît : du papier
                LD C,A
                LD A,(VDIR)
                OR A
                LD A,0
                JP NZ,FILLR             ; vers le bas : les k premières lignes
                LD A,(VROWS)
                SUB C
                JP FILLR                ; vers le haut : les k dernières
        VALL:   LD A,(VROWS)
                LD C,A
                XOR A
                JP FILLR
                ; rotation vers le haut de VROT lignes : la ligne i reçoit la ligne i + VROT (modulo la hauteur), par cycles
        VROTAT: XOR A
                LD (VMOV),A
                LD (VCYC),A
        VR1:    LD A,(VCYC)
                LD (VCUR),A
                CALL ROWAT              ; la première ligne du cycle est gardée
                LD DE,RB
                LD BC,(VNBW)
                LDIR
        VR2:    LD A,(VROT)
                LD B,A
                LD A,(VCUR)
                ADD A,B                 ; j = i + k
                LD HL,VROWS
                JR C,VR3
                CP (HL)
                JR C,VR4
        VR3:    SUB (HL)
        VR4:    LD B,A
                LD A,(VCYC)
                CP B
                JR Z,VR5                ; retour au début du cycle
                LD A,(VCUR)
                LD C,A
                LD A,B
                LD (VCUR),A
                PUSH BC
                LD A,B
                CALL COPYR              ; ligne j vers la ligne i
                POP BC
                LD HL,VMOV
                INC (HL)
                JR VR2
        VR5:    LD A,(VCUR)             ; la ligne gardée va à la dernière place du cycle
                CALL ROWAT
                EX DE,HL
                LD HL,RB
                LD BC,(VNBW)
                LDIR
                LD HL,VMOV
                INC (HL)
                LD HL,VCYC
                INC (HL)
                LD A,(VROWS)
                LD B,A
                LD A,(VMOV)
                CP B
                JR C,VR1
                RET
                ; ---- les colonnes : dx ----
        HORZ:   LD HL,(PDX)
                LD A,H
                OR L
                RET Z
                CALL ABS
                LD (VDIR),A             ; 0 : vers la gauche, 1 : vers la droite
                PUSH HL
                LD HL,(VNBW)            ; largeur en points
                LD A,(VL2)
                LD B,A
        H0:     ADD HL,HL
                DJNZ H0
                EX DE,HL
                POP HL
                PUSH HL
                OR A
                SBC HL,DE
                POP HL
                JR C,H1
                LD A,(PLOOP)            ; plus que la largeur
                OR A
                JR Z,HALL
                CALL MODU
                LD A,H
                OR L
                RET Z
        H1:     LD A,(VL2)              ; octets entiers et points qui restent
                LD B,A
                LD A,1
        H2:     ADD A,A
                DJNZ H2
                DEC A
                AND L
                LD (VS),A
                CALL SHR
                LD A,L
                LD (VKB),A
                LD A,(VMODE)            ; la routine d'un point du MODE
                ADD A,A
                LD E,A
                LD D,0
                LD A,(VDIR)
                OR A
                LD HL,TGAUCHE
                JR Z,H3
                LD HL,TDROITE
        H3:     ADD HL,DE
                LD E,(HL)
                INC HL
                LD D,(HL)
                LD (FG+1),DE
                LD (FD+1),DE
                XOR A
                LD (VCUR),A
        H4:     LD A,(VCUR)
                CALL ROWAT
                LD A,(VKB)
                OR A
                CALL NZ,BYTES
                LD A,(VS)
                OR A
                JR Z,H6
                LD B,A
        H5:     PUSH BC
                LD A,(VCUR)
                CALL ROWAT
                LD A,(VDIR)
                OR A
                JR NZ,H5D
                CALL PXG
                JR H5E
        H5D:    CALL PXD
        H5E:    POP BC
                DJNZ H5
        H6:     LD HL,VCUR
                INC (HL)
                LD A,(VROWS)
                CP (HL)
                JR NZ,H4
                RET
        HALL:   LD A,(VROWS)
                LD C,A
                XOR A
                JP FILLR
                ; octets entiers : HL = la ligne ; elle est gardée en RB, puis recopiée décalée de VKB octets
        BYTES:  PUSH HL
                LD DE,RB
                LD BC,(VNBW)
                LDIR
                POP DE                  ; DE = la ligne
                LD A,(VKB)
                LD C,A
                LD B,0
                LD A,(VNB)
                SUB C
                LD (VNMK),A             ; octets qui restent dans la zone
                LD A,(VDIR)
                OR A
                JR NZ,BYTESD
                LD HL,RB                ; vers la gauche : RB + k au début, puis ce qui revient (ou du papier)
                ADD HL,BC
                LD A,(VNMK)
                LD C,A
                LDIR
                LD A,(VKB)
                LD C,A
                LD HL,RB
                JR ENDB
        BYTESD: LD A,(VNMK)             ; vers la droite : ce qui revient (ou du papier), puis RB au bout
                LD C,A
                LD HL,RB
                ADD HL,BC
                LD A,(VKB)
                LD C,A
                CALL ENDB
                LD HL,RB
                LD A,(VNMK)
                LD C,A
                LDIR
                RET
                ; C octets de HL vers DE (boucle), ou C octets de papier en DE
        ENDB:   LD B,0
                LD A,(PLOOP)
                OR A
                JR Z,ENDB1
                LDIR
                RET
        ENDB1:  LD A,(VFILL)
        ENDB2:  LD (DE),A
                INC DE
                DEC C
                JR NZ,ENDB2
                RET
                ; un point vers la gauche : de la fin vers le début ; le point qui entre vient du premier octet (boucle)
                ; ou du papier
        PXG:    PUSH HL
                LD A,(PLOOP)
                OR A
                LD A,(VFILL)
                JR Z,PXG1
                LD A,(HL)
        PXG1:   LD C,A
                POP HL
                LD A,(VNB)
                LD E,A
                LD D,0
                ADD HL,DE
                DEC HL
                LD D,A
        PXG2:   LD A,(HL)
                LD E,A
        FG:     CALL SL1
                LD (HL),A
                LD C,E
                DEC HL
                DEC D
                JR NZ,PXG2
                RET
                ; un point vers la droite : du début vers la fin ; le point qui entre vient du dernier octet ou du papier
        PXD:    PUSH HL
                LD A,(PLOOP)
                OR A
                LD A,(VFILL)
                JR Z,PXD1
                LD A,(VNB)
                LD E,A
                LD D,0
                ADD HL,DE
                DEC HL
                LD A,(HL)
        PXD1:   LD C,A
                POP HL
                LD A,(VNB)
                LD D,A
        PXD2:   LD A,(HL)
                LD E,A
        FD:     CALL SR1
                LD (HL),A
                LD C,E
                INC HL
                DEC D
                JR NZ,PXD2
                RET
                ; A = octet, C = octet voisin -> A décalé d'un point (B détruit)
        SR0:    SRL A
                AND &55
                LD B,A
                LD A,C
                ADD A,A
                AND &AA
                OR B
                RET
        SL0:    ADD A,A
                AND &AA
                LD B,A
                LD A,C
                SRL A
                AND &55
                OR B
                RET
        SR1:    SRL A
                AND &77
                LD B,A
                LD A,C
                ADD A,A
                ADD A,A
                ADD A,A
                AND &88
                OR B
                RET
        SL1:    ADD A,A
                AND &EE
                LD B,A
                LD A,C
                SRL A
                SRL A
                SRL A
                AND &11
                OR B
                RET
        SR2:    SRL A
                LD B,A
                LD A,C
                RRCA
                AND &80
                OR B
                RET
        SL2:    ADD A,A
                LD B,A
                LD A,C
                RLCA
                AND 1
                OR B
                RET
        TGAUCHE: DEFW SL0,SL1,SL2
        TDROITE: DEFW SR0,SR1,SR2
        PX:     DEFW 0
        PY:     DEFW 0
        PW:     DEFW 0
        PH:     DEFW 0
        PDX:    DEFW 0
        PDY:    DEFW 0
        PLOOP:  DEFB 0
        PSITE:  DEFW 0
        VMODE:  DEFB 0
        VL2:    DEFB 0
        VMAXX:  DEFW 0
        VXB0:   DEFB 0
        VXB1:   DEFB 0
        VNB:    DEFB 0
        VNBW:   DEFW 0
        VY0:    DEFB 0
        VY1:    DEFB 0
        VROWS:  DEFB 0
        VFILL:  DEFB 0
        VDIR:   DEFB 0
        VK:     DEFB 0
        VROT:   DEFB 0
        VMOV:   DEFB 0
        VCYC:   DEFB 0
        VCUR:   DEFB 0
        VKB:    DEFB 0
        VS:     DEFB 0
        VNMK:   DEFB 0
        RB:     DEFS 80
        """;

    /// <summary>Écrit le module dans le programme.</summary>
    public static void Emit(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(Source, emitter, "rt_sc_", _ => null);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module SCROLL : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }
}
