// Copyright (C) 2026 RetroPoke
// Ce module fait partie de CPC BASIC IDE.
// Il est publié sous la licence publique générale GNU, version 3, avec l'exception
// de liaison pour la bibliothèque d'exécution décrite dans docs/RUNTIME-EXCEPTION.md.
// Voir aussi le fichier LICENSE.

using CpcBasic.Core.Assembly;

namespace CpcBasic.Core.Codegen;

/// <summary>
/// Sprites (D198) : DEFSPR n, "ligne", ... donne l'image ; SPRITE n, x, y la montre (ou la déplace) en gardant le décor
/// dessous ; SPRITE n la cache et remet le décor. Coordonnées du MODE, coin en haut à gauche (comme BOX), au point près
/// (D199 : image décalée préparée une fois par décalage, puis gardée). Le compilateur prépare l'image des trois MODE
/// (Build) ; le module (Emit) est écrit en assembleur. COLLIDE(a, b) (D200) : les rectangles des deux dessins montrés.
/// Sprites qui se croisent (D201) : le plus grand numéro passe devant ; les sprites au-dessus qui touchent la zone
/// changée sont enlevés puis remis, pour que chacun garde le bon décor.
/// </summary>
public static class SpriteRuntime
{
    /// <summary>Numéros des sprites : de 1 à MaxNumber ; un dessin a au plus MaxSize points de large et de haut.</summary>
    public const int MaxNumber = 16, MaxSize = 16;

    public const string DefLabel = "rt_spr_DEF";        // A = numéro, HL = description
    public const string ShowLabel = "rt_spr_SHOW";      // rt_spr_SN, rt_spr_SX, rt_spr_SY
    public const string HideLabel = "rt_spr_HIDE";      // rt_spr_SN
    public const string NumberLabel = "rt_spr_SN";
    public const string XLabel = "rt_spr_SX";
    public const string YLabel = "rt_spr_SY";
    public const string CollideLabel = "rt_spr_COLL";   // D200 : L = a, E = b -> HL = -1 (se touchent) ou 0

    const string Source = """
                ; ---------- sprites (D198) : DEFSPR, SPRITE n, x, y ; SPRITE n ----------
                ; Chaque sprite (1 à 16) a 16 octets en TABLE + (n - 1) x 16 : +0 et +1 sa description (0 : pas défini),
                ; +2 montré (1) ou non (0), +3 et +4 adresse dans l'écran, +5 octets par ligne, +6 lignes, +8 à +11 x et y,
                ; +12 et +13 où est gardé le décor, +14 l'octet de départ dans la ligne (D273).
                ; Description (préparée par le compilateur) : largeur, hauteur (en points), adresse du décor gardé, adresse des
                ; images décalées (D199), MODE de ces images (&FF : aucun), images déjà prêtes (bit 0 : décalée d'un point...),
                ; puis pour les MODE 0, 1 et 2 : octets par ligne, puis pour chaque octet de chaque ligne, l'image et ce qui
                ; reste du décor.
                ; DEF : A = numéro, HL = description
        DEF:    PUSH IX
                PUSH HL
                CALL ENTRYA
                POP HL
                JR Z,DEFF
                LD (IX+0),L
                LD (IX+1),H
        DEFF:   POP IX
                RET
                ; IX = case du sprite A ; Z si A n'est pas de 1 à 16
        ENTRYA: DEC A
                CP 16
                JR NC,ENTNO
                LD L,A
                LD H,0
                ADD HL,HL
                ADD HL,HL
                ADD HL,HL
                ADD HL,HL
                LD DE,TABLE
                ADD HL,DE
                PUSH HL
                POP IX
                OR 1
                RET
        ENTNO:  XOR A
                RET
                ; SPRITE SN, SX, SY : montré (ou déplacé) ; coin en haut à gauche en SX, SY (points du MODE)
        SHOW:   CALL &B903
                PUSH AF
                PUSH IX
                LD A,1
                CALL CHANGE
                POP IX
                POP AF
                JP &B90C
                ; SPRITE SN : caché, le décor remis
        HIDE:   CALL &B903
                PUSH AF
                PUSH IX
                XOR A
                CALL CHANGE
                POP IX
                POP AF
                JP &B90C
                ; ---- sprites qui se croisent (D201) : le plus grand numéro passe devant. Avant de changer le sprite SN
                ; (A = 1 montré, 0 caché), les sprites de numéro plus grand qui touchent la zone changée sont enlevés (du plus
                ; grand au plus petit), puis remis après (du plus petit au plus grand) : chacun garde ainsi le bon décor.
                ; La zone : un rectangle qui grandit avec chaque sprite enlevé (+7 octets de marge : octets partagés) ----
        CHANGE: LD (SPACT),A
                LD A,(SN)
                LD (SVN),A
                CALL ENTRYA
                RET Z
                LD L,(IX+0)
                LD H,(IX+1)
                LD A,H
                OR L
                RET Z                   ; pas défini
                CALL ABOVE              ; aucun sprite montré au-dessus : le chemin court
                JR NZ,CH0
                LD A,(SPACT)
                OR A
                JP Z,RESTORE
                JP SHOW1
        CH0:    XOR A
                LD (BOXE),A
                LD (LIFTS),A
                LD A,(SVN)              ; la zone : l'ancienne place...
                CALL CINFO
                CALL NZ,BOXADD
                LD A,(SPACT)
                OR A
                JR Z,CH1
                LD A,(SVN)              ; ... et la nouvelle
                CALL ENTRYA
                LD L,(IX+0)
                LD H,(IX+1)
                LD B,(HL)
                INC HL
                LD C,(HL)
                LD HL,(SX)
                LD DE,(SY)
                CALL BOXADD
        CH1:    LD A,(SVN)              ; quels sprites au-dessus enlever (du plus petit au plus grand)
                CALL ENTRYA
                CALL COUNT
        CH2:    LD DE,16
                ADD IX,DE
                LD (IX+7),0
                LD A,(IX+2)
                OR A
                JR Z,CH3
                PUSH BC
                LD L,(IX+0)
                LD H,(IX+1)
                LD B,(HL)
                INC HL
                LD C,(HL)
                LD L,(IX+8)
                LD H,(IX+9)
                LD E,(IX+10)
                LD D,(IX+11)
                PUSH HL
                PUSH DE
                PUSH BC
                CALL BOXHIT
                POP BC
                POP DE
                POP HL
                JR NC,CH2A
                LD (IX+7),1
                LD A,1
                LD (LIFTS),A
                CALL BOXADD
        CH2A:   POP BC
        CH3:    DJNZ CH2
                LD A,(LIFTS)            ; aucun à enlever : le chemin court
                OR A
                JR NZ,CH4
                LD A,(SVN)
                CALL ENTRYA
                LD A,(SPACT)
                OR A
                JP Z,RESTORE
                JP SHOW1
        CH4:    CALL COUNT              ; enlevés, du plus grand au plus petit (IX : le sprite 16)
        CH5:    PUSH BC
                LD A,(IX+7)
                OR A
                CALL NZ,RESTORE
                LD DE,-16
                ADD IX,DE
                POP BC
                DJNZ CH5
                LD A,(SVN)              ; le sprite demandé
                LD (SN),A
                CALL ENTRYA
                LD A,(SPACT)
                OR A
                JR NZ,CH8
                CALL RESTORE
                JR CH9
        CH8:    CALL SHOW1
        CH9:    LD A,(SVN)              ; puis les autres remis, du plus petit au plus grand
        CH10:   INC A
                CP 17
                RET NC
                LD (CK),A
                CALL ENTRYA
                LD A,(IX+7)
                OR A
                JR Z,CH11
                LD (IX+7),0
                LD A,(CK)
                LD (SN),A
                LD L,(IX+8)
                LD H,(IX+9)
                LD (SX),HL
                LD L,(IX+10)
                LD H,(IX+11)
                LD (SY),HL
                CALL SHOW1
        CH11:   LD A,(CK)
                JR CH10
                ; B = nombre de sprites au-dessus de SVN (16 - SVN)
        COUNT:  LD A,(SVN)
                LD B,A
                LD A,16
                SUB B
                LD B,A
                RET
                ; NZ si un sprite de numéro plus grand que SVN est montré (IX : la case de SVN, gardée)
        ABOVE:  CALL COUNT
                RET Z
                PUSH IX
                LD DE,16
        AB1:    ADD IX,DE
                LD A,(IX+2)
                OR A
                JR NZ,AB2
                DJNZ AB1
        AB2:    POP IX
                RET
                ; HL = x, DE = y, B = largeur, C = hauteur -> TX1, TY1, TX2, TY2 (décalés de &8000 : comparés sans signe)
        BOXT:   LD A,H
                XOR &80
                LD H,A
                LD A,D
                XOR &80
                LD D,A
                LD (TY1),DE
                PUSH BC
                LD BC,7                 ; marge à gauche
                OR A
                SBC HL,BC
                JR NC,BT1
                LD HL,0
        BT1:    LD (TX1),HL
                POP BC
                LD A,B
                ADD A,14                ; largeur et les deux marges
                LD E,A
                LD D,0
                ADD HL,DE
                JR NC,BT2
                LD HL,&FFFF
        BT2:    LD (TX2),HL
                LD HL,(TY1)
                LD E,C
                LD D,0
                ADD HL,DE
                JR NC,BT3
                LD HL,&FFFF
        BT3:    LD (TY2),HL
                RET
                ; la zone agrandie pour contenir ce rectangle
        BOXADD: CALL BOXT
                LD A,(BOXE)
                OR A
                JR NZ,BA1
                INC A
                LD (BOXE),A
                LD HL,TX1
                LD DE,BX1
                LD BC,8
                LDIR
                RET
        BA1:    LD HL,(TX1)
                LD DE,(BX1)
                OR A
                SBC HL,DE
                JR NC,BA2
                LD HL,(TX1)
                LD (BX1),HL
        BA2:    LD HL,(TY1)
                LD DE,(BY1)
                OR A
                SBC HL,DE
                JR NC,BA3
                LD HL,(TY1)
                LD (BY1),HL
        BA3:    LD HL,(BX2)
                LD DE,(TX2)
                OR A
                SBC HL,DE
                JR NC,BA4
                LD (BX2),DE
        BA4:    LD HL,(BY2)
                LD DE,(TY2)
                OR A
                SBC HL,DE
                RET NC
                LD (BY2),DE
                RET
                ; retenue si ce rectangle touche la zone
        BOXHIT: LD A,(BOXE)
                OR A
                RET Z
                CALL BOXT
                LD HL,(TX1)
                LD DE,(BX2)
                OR A
                SBC HL,DE
                RET NC
                LD HL,(BX1)
                LD DE,(TX2)
                OR A
                SBC HL,DE
                RET NC
                LD HL,(TY1)
                LD DE,(BY2)
                OR A
                SBC HL,DE
                RET NC
                LD HL,(BY1)
                LD DE,(TY2)
                OR A
                SBC HL,DE
                RET
        SHOW1:  LD A,(SN)
                CALL ENTRYA
                RET Z
                LD L,(IX+0)
                LD H,(IX+1)
                LD A,H
                OR L
                RET Z                   ; pas défini
                LD A,(IX+2)             ; D273 : déjà montré ? l'ancienne place est gardée, remise seulement à la fin
                LD (OLDON),A            ; (pas d'effacement visible : plus de scintillement)
                OR A
                JR Z,SHN
                LD A,(IX+14)
                LD (OXB),A
                LD A,(IX+10)
                LD (OY),A
                LD A,(IX+5)
                LD (OWB),A
                LD A,(IX+6)
                LD (OH),A
                LD L,(IX+3)
                LD H,(IX+4)
                LD (OADDR),HL
                LD L,(IX+12)
                LD H,(IX+13)
                LD (OBG),HL
        SHN:    LD L,(IX+0)
                LD H,(IX+1)
                LD (SPDESC),HL
                INC HL
                LD A,(HL)
                LD (SPH),A              ; hauteur
                INC HL
                LD E,(HL)
                INC HL
                LD D,(HL)
                INC HL
                LD (SPBG),DE            ; où garder le décor
                LD DE,4
                ADD HL,DE               ; les images décalées : voir SHPREP
                PUSH HL
                CALL &BC11              ; MODE : 0, 1 ou 2
                POP HL
                AND 3
                CP 3
                JR NZ,SH0
                XOR A
        SH0:    LD (SPMODE),A
                OR A
                JR Z,SH2
                LD B,A                  ; on saute les MODE d'avant
        SH1:    PUSH BC
                LD E,(HL)
                LD D,0
                PUSH HL
                LD HL,0
                LD A,(SPH)
                LD B,A
        SH1A:   ADD HL,DE
                DJNZ SH1A
                ADD HL,HL
                INC HL
                EX DE,HL
                POP HL
                ADD HL,DE
                POP BC
                DJNZ SH1
        SH2:    LD A,(HL)
                LD (SPWB),A             ; octets par ligne dans ce MODE
                INC HL
                LD (SPDATA),HL
                CALL SHPREP             ; x pas au début d'un octet : l'image décalée (D199)
                LD HL,(SX)              ; octet de départ : x / points par octet (dans l'écran, sinon pas montré)
                BIT 7,H
                JP NZ,SHFAIL
                LD A,(SPMODE)
                INC A
                LD B,A
        SH3:    SRL H
                RR L
                DJNZ SH3
                LD A,H
                OR A
                JP NZ,SHFAIL
                LD A,(SPWB)
                ADD A,L
                CP 81
                JP NC,SHFAIL
                LD A,L
                LD (SPXB),A
                LD HL,(SY)
                LD A,H
                OR A
                JP NZ,SHFAIL
                LD A,(SPH)
                ADD A,L
                JP C,SHFAIL
                CP 201
                JP NC,SHFAIL
                LD A,L                  ; adresse : &C000 + (y and 7) x &800 + (y / 8) x 80 + octet
                AND 7
                ADD A,A
                ADD A,A
                ADD A,A
                ADD A,&C0
                LD D,A
                LD E,0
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
                LD A,(SPXB)
                LD E,A
                LD D,0
                ADD HL,DE
                LD (NADDR),HL           ; D273
                LD (IX+3),L             ; la case du sprite : où il est, sa taille, son décor
                LD (IX+4),H
                LD A,(SPWB)
                LD (IX+5),A
                LD A,(SPH)
                LD (IX+6),A
                LD DE,(SPBG)
                LD (IX+12),E
                LD (IX+13),D
                LD DE,(SX)
                LD (IX+8),E
                LD (IX+9),D
                LD DE,(SY)
                LD (IX+10),E
                LD (IX+11),D
                LD (IX+2),1
                LD A,(SPXB)             ; D273 : l'octet de départ, pour le prochain déplacement
                LD (IX+14),A
                LD A,(OLDON)
                OR A
                JP NZ,MOVE
                LD DE,(SPBG)            ; décor gardé, puis l'image posée par-dessus
                LD IX,(SPDATA)
                LD A,(SPH)
                LD C,A
        SH4:    PUSH HL
                LD A,(SPWB)
                LD B,A
        SH5:    LD A,(HL)
                LD (DE),A
                AND (IX+1)
                OR (IX+0)
                LD (HL),A
                INC HL
                INC DE
                INC IX
                INC IX
                DJNZ SH5
                POP HL
                CALL NEXTL
                DEC C
                JR NZ,SH4
                RET
                ; ---- D273 : sprite déplacé sans effacement visible. A : le décor de la nouvelle place, dans BUF (là où
                ; l'ancienne place couvrait l'écran, le décor gardé, pas l'image) ; B : l'image posée ; C : l'ancienne place
                ; remise là où la nouvelle ne la couvre pas ; D : BUF devient le décor gardé du sprite ----
        MOVE:   LD HL,(NADDR)
                LD DE,BUF
                LD A,(SY)
                LD (CY),A
                LD A,(SPH)
                LD C,A
        MA1:    PUSH HL
                LD A,(SPXB)
                LD (CX),A
                LD A,(SPWB)
                LD B,A
        MA2:    PUSH HL
                CALL INOLD
                JR C,MA3
                LD A,(HL)
                POP HL
                JR MA4
        MA3:    POP HL
                LD A,(HL)
        MA4:    LD (DE),A
                INC HL
                INC DE
                LD A,(CX)
                INC A
                LD (CX),A
                DJNZ MA2
                POP HL
                CALL NEXTL
                LD A,(CY)
                INC A
                LD (CY),A
                DEC C
                JR NZ,MA1
                LD HL,(NADDR)
                LD DE,BUF
                LD IX,(SPDATA)
                LD A,(SPH)
                LD C,A
        MB1:    PUSH HL
                LD A,(SPWB)
                LD B,A
        MB2:    LD A,(DE)
                AND (IX+1)
                OR (IX+0)
                LD (HL),A
                INC HL
                INC DE
                INC IX
                INC IX
                DJNZ MB2
                POP HL
                CALL NEXTL
                DEC C
                JR NZ,MB1
                LD HL,(OADDR)
                LD DE,(OBG)
                LD A,(OY)
                LD (CY),A
                LD A,(OH)
                LD C,A
        MC1:    PUSH HL
                LD A,(OXB)
                LD (CX),A
                LD A,(OWB)
                LD B,A
        MC2:    CALL INNEW
                JR NC,MC3
                LD A,(DE)
                LD (HL),A
        MC3:    INC HL
                INC DE
                LD A,(CX)
                INC A
                LD (CX),A
                DJNZ MC2
                POP HL
                CALL NEXTL
                LD A,(CY)
                INC A
                LD (CY),A
                DEC C
                JR NZ,MC1
                LD A,(SPWB)
                LD E,A
                LD D,0
                LD HL,0
                LD A,(SPH)
                LD B,A
        MD1:    ADD HL,DE
                DJNZ MD1
                LD B,H
                LD C,L
                LD HL,BUF
                LD DE,(SPBG)
                LDIR
                RET
                ; pas montré à la nouvelle place : l'ancienne est remise (le sprite est caché)
        SHFAIL: LD A,(OLDON)
                OR A
                RET Z
                JP RESTORE
                ; l'octet (CX, CY) dans l'ancienne place ? NC : oui, HL = son décor gardé ; retenue : non (BC, DE gardés)
        INOLD:  PUSH BC
                PUSH DE
                LD A,(CY)
                LD HL,OY
                SUB (HL)
                JR C,INO
                LD HL,OH
                CP (HL)
                JR NC,INO
                LD B,A
                LD A,(CX)
                LD HL,OXB
                SUB (HL)
                JR C,INO
                LD HL,OWB
                CP (HL)
                JR NC,INO
                LD E,A
                LD D,0
                LD HL,(OBG)
                ADD HL,DE
                LD A,(OWB)
                LD E,A
                INC B
                JR INL2
        INL1:   ADD HL,DE
        INL2:   DJNZ INL1
                POP DE
                POP BC
                OR A
                RET
        INO:    POP DE
                POP BC
                SCF
                RET
                ; l'octet (CX, CY) dans la nouvelle place ? NC : oui ; retenue : non (BC, DE, HL gardés)
        INNEW:  PUSH HL
                LD A,(CY)
                LD HL,SY
                SUB (HL)
                JR C,INN
                LD HL,SPH
                CP (HL)
                JR NC,INN
                LD A,(CX)
                LD HL,SPXB
                SUB (HL)
                JR C,INN
                LD HL,SPWB
                CP (HL)
                JR NC,INN
                POP HL
                OR A
                RET
        INN:    POP HL
                SCF
                RET
                ; ---- COLLIDE(a, b) (D200) : L = a, E = b -> HL = -1 si les deux sprites sont montrés et que leurs
                ; rectangles (largeur x hauteur du dessin) ont au moins un point commun, sinon 0 ----
        COLL:   PUSH IX
                LD A,E
                LD (CB),A
                LD A,L
                CALL CINFO
                JR Z,COLNO
                LD (CAX),HL
                LD (CAY),DE
                LD A,B
                LD (CAW),A
                LD A,C
                LD (CAH),A
                LD A,(CB)
                CALL CINFO
                JR Z,COLNO
                LD (CBX),HL
                LD (CBY),DE
                LD A,B
                LD (CBW),A
                LD A,C
                LD (CBH),A
                LD HL,(CAX)             ; xa < xb + largeur b
                LD DE,(CBX)
                LD A,(CBW)
                CALL LT
                JR NC,COLNO
                LD HL,(CBX)             ; xb < xa + largeur a
                LD DE,(CAX)
                LD A,(CAW)
                CALL LT
                JR NC,COLNO
                LD HL,(CAY)             ; ya < yb + hauteur b
                LD DE,(CBY)
                LD A,(CBH)
                CALL LT
                JR NC,COLNO
                LD HL,(CBY)             ; yb < ya + hauteur a
                LD DE,(CAY)
                LD A,(CAH)
                CALL LT
                JR NC,COLNO
                LD HL,&FFFF
                POP IX
                RET
        COLNO:  LD HL,0
                POP IX
                RET
                ; sprite A montré : HL = x, DE = y, B = largeur, C = hauteur (Z faux) ; sinon Z
        CINFO:  CALL ENTRYA
                RET Z
                LD A,(IX+2)
                OR A
                RET Z
                LD L,(IX+0)
                LD H,(IX+1)
                LD B,(HL)
                INC HL
                LD C,(HL)
                LD L,(IX+8)
                LD H,(IX+9)
                LD E,(IX+10)
                LD D,(IX+11)
                RET
                ; retenue si HL < DE + A
        LT:     PUSH HL
                LD L,A
                LD H,0
                ADD HL,DE
                EX DE,HL
                POP HL
                OR A
                SBC HL,DE
                RET
                ; ---- position au point près (D199) : x pas au début d'un octet -> l'image décalée de s points vers la droite,
                ; un octet de plus par ligne ; préparée une fois par décalage et gardée (place réservée par le compilateur) ----
        SHPREP: LD A,(SPMODE)
                LD E,A
                ADD A,A
                ADD A,E
                LD E,A
                LD D,0
                LD HL,SHTAB
                ADD HL,DE               ; points par octet - 1, points par octet, masque des points
                LD A,(SX)
                AND (HL)
                RET Z                   ; au début d'un octet : l'image telle quelle
                LD (SPS),A              ; s : décalage
                LD B,A
                INC HL
                LD A,(HL)
                SUB B
                LD (SPKS),A             ; points par octet - s
                INC HL
                LD C,(HL)
                LD A,&FF
        SHP1:   SRL A                   ; masque : la place des points venus de cet octet
                AND C
                DJNZ SHP1
                LD (SPM),A
                LD A,(SPWB)             ; taille d'une image décalée : (octets + 1) x hauteur x 2
                INC A
                LD E,A
                LD D,0
                LD HL,0
                LD A,(SPH)
                LD B,A
        SHP2:   ADD HL,DE
                DJNZ SHP2
                ADD HL,HL
                EX DE,HL                ; DE = taille
                LD HL,(SPDESC)
                LD BC,6
                ADD HL,BC
                LD A,(SPMODE)
                CP (HL)
                JR Z,SHP3
                LD (HL),A               ; autre MODE : les images gardées ne servent plus
                INC HL
                LD (HL),0
                DEC HL
        SHP3:   INC HL
                PUSH HL                 ; HL = images prêtes
                DEC HL
                DEC HL
                LD A,(HL)
                DEC HL
                LD L,(HL)
                LD H,A                  ; HL = début des images décalées
                LD A,(SPS)
                LD B,A
                LD C,1                  ; C = bit de ce décalage
                JR SHP5
        SHP4:   ADD HL,DE
                SLA C
        SHP5:   DJNZ SHP4
                LD (SPDATA2),HL
                POP HL
                LD A,(HL)
                AND C
                JR NZ,SHP6              ; déjà prête
                LD A,(HL)
                OR C
                LD (HL),A
                CALL SHIFT
        SHP6:   LD HL,(SPDATA2)
                LD (SPDATA),HL
                LD A,(SPWB)
                INC A
                LD (SPWB),A
                RET
                ; l'image (SPDATA, SPWB octets, SPH lignes) décalée de SPS points, rangée en SPDATA2
        SHIFT:  PUSH IX
                LD HL,(SPDATA)
                LD IX,(SPDATA2)
                LD A,(SPH)
                LD C,A
        SF1:    XOR A
                LD (SPPI),A
                DEC A
                LD (SPPK),A
                LD A,(SPWB)
                LD B,A
        SF2:    LD A,(SPPI)
                LD E,A
                LD A,(HL)
                LD (SPPI),A
                CALL COMB
                LD (IX+0),A
                INC HL
                LD A,(SPPK)
                LD E,A
                LD A,(HL)
                LD (SPPK),A
                CALL COMB
                LD (IX+1),A
                INC HL
                INC IX
                INC IX
                DJNZ SF2
                LD A,(SPPI)             ; un octet de plus : la fin de l'image
                LD E,A
                XOR A
                CALL COMB
                LD (IX+0),A
                LD A,(SPPK)
                LD E,A
                LD A,&FF
                CALL COMB
                LD (IX+1),A
                INC IX
                INC IX
                DEC C
                JR NZ,SF1
                POP IX
                RET
                ; A = ((A décalé de s) et M) ou ((E décalé de points par octet - s, vers la gauche) et non M) ; D, E changés
        COMB:   LD D,A
                LD A,(SPS)
        CB1:    SRL D
                DEC A
                JR NZ,CB1
                LD A,(SPKS)
        CB2:    SLA E
                DEC A
                JR NZ,CB2
                LD A,(SPM)
                AND D
                LD D,A
                LD A,(SPM)
                CPL
                AND E
                OR D
                RET
        SHTAB:  DEFB 1,2,&55,3,4,&77,7,8,&7F
                ; le décor du sprite IX remis s'il est montré
        RESTORE: LD A,(IX+2)
                OR A
                RET Z
                LD (IX+2),0
                LD L,(IX+3)
                LD H,(IX+4)
                LD E,(IX+12)
                LD D,(IX+13)
                LD C,(IX+6)
        RS1:    PUSH HL
                LD B,(IX+5)
        RS2:    LD A,(DE)
                LD (HL),A
                INC HL
                INC DE
                DJNZ RS2
                POP HL
                CALL NEXTL
                DEC C
                JR NZ,RS1
                RET
                ; HL = début de la ligne de points suivante
        NEXTL:  LD A,H
                ADD A,8
                LD H,A
                RET NC
                LD A,L
                ADD A,&50
                LD L,A
                LD A,H
                ADC A,&C0
                LD H,A
                RET
        SN:     DEFS 1
        SX:     DEFS 2
        SY:     DEFS 2
        SPH:    DEFS 1
        SPBG:   DEFS 2
        SPMODE: DEFS 1
        SPWB:   DEFS 1
        SPXB:   DEFS 1
        SPDATA: DEFS 2
        SPDATA2: DEFS 2
        SPDESC: DEFS 2
        SPS:    DEFS 1
        SPKS:   DEFS 1
        SPM:    DEFS 1
        SPPI:   DEFS 1
        SPPK:   DEFS 1
        CB:     DEFS 1
        CAX:    DEFS 2
        CAY:    DEFS 2
        CAW:    DEFS 1
        CAH:    DEFS 1
        CBX:    DEFS 2
        CBY:    DEFS 2
        CBW:    DEFS 1
        CBH:    DEFS 1
        SPACT:  DEFS 1
        SVN:    DEFS 1
        CK:     DEFS 1
        BOXE:   DEFS 1
        LIFTS:  DEFS 1
        TX1:    DEFS 2
        TY1:    DEFS 2
        TX2:    DEFS 2
        TY2:    DEFS 2
        BX1:    DEFS 2
        BY1:    DEFS 2
        BX2:    DEFS 2
        BY2:    DEFS 2
        OLDON:  DEFS 1
        OXB:    DEFS 1
        OY:     DEFS 1
        OWB:    DEFS 1
        OH:     DEFS 1
        OADDR:  DEFS 2
        OBG:    DEFS 2
        NADDR:  DEFS 2
        CX:     DEFS 1
        CY:     DEFS 1
        BUF:    DEFS 160
        TABLE:  DEFS 256
        """;

    /// <summary>Écrit le module dans le programme.</summary>
    public static void Emit(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(Source, emitter, "rt_spr_", _ => null);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module des sprites : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }

    /// <summary>
    /// L'image préparée pour les MODE 0, 1 et 2 : pour chacun, les octets par ligne, puis pour chaque octet de chaque
    /// ligne, l'image (les stylos placés comme le CPC les range) et ce qui reste du décor (bits à 1). Un « . » laisse
    /// voir le décor ; 0 à 9 et A à F : le stylo (gardé selon le MODE : 16, 4 ou 2 encres). BackgroundSize : place pour
    /// garder le décor (le MODE le plus large, plus un octet pour la position au point près). CacheSize : place pour les
    /// images décalées d'un MODE (D199 : 1, 3 ou 7 décalages, d'un octet de plus par ligne).
    /// </summary>
    public static (byte[] Blocks, int BackgroundSize, int CacheSize) Build(IReadOnlyList<string> rows)
    {
        int width = rows[0].Length, height = rows.Count, widest = 0, cache = 0;
        var blocks = new List<byte>();
        for (int mode = 0; mode < 3; mode++)
        {
            int perByte = 2 << mode;
            int bytes = (width + perByte - 1) / perByte;
            widest = Math.Max(widest, bytes);
            cache = Math.Max(cache, (perByte - 1) * (bytes + 1) * height * 2);
            blocks.Add((byte)bytes);
            foreach (string row in rows)
            {
                for (int b = 0; b < bytes; b++)
                {
                    int image = 0, keep = 0xFF;
                    for (int i = 0; i < perByte; i++)
                    {
                        int x = b * perByte + i;
                        if (x >= width || row[x] == '.')
                            continue;
                        int pen = Convert.ToInt32(row[x].ToString(), 16);
                        image |= Encode(mode, pen, i);
                        keep &= ~PixelMask(mode, i);
                    }
                    blocks.Add((byte)image);
                    blocks.Add((byte)(keep & 0xFF));
                }
            }
        }
        return (blocks.ToArray(), (widest + 1) * height, cache);
    }

    /// <summary>Les bits du point i (0 = à gauche) dans un octet de l'écran.</summary>
    public static int PixelMask(int mode, int i) => mode switch
    {
        2 => 0x80 >> i,
        1 => (0x80 >> i) | (0x08 >> i),
        _ => (0x80 >> i) | (0x20 >> i) | (0x08 >> i) | (0x02 >> i)
    };

    /// <summary>Le stylo pen pour le point i : bits du stylo entrelacés comme le CPC les range.</summary>
    public static int Encode(int mode, int pen, int i) => mode switch
    {
        2 => (pen & 1) << (7 - i),
        1 => ((pen & 1) << (7 - i)) | (((pen >> 1) & 1) << (3 - i)),
        _ => ((pen & 1) << (7 - i)) | (((pen >> 1) & 1) << (3 - i)) | (((pen >> 2) & 1) << (5 - i)) | (((pen >> 3) & 1) << (1 - i))
    };
}
