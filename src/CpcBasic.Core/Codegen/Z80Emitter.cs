// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

namespace CpcBasic.Core.Codegen;

/// <summary>
/// Petit assembleur Z80 : on écrit les instructions une par une, avec des étiquettes (labels)
/// dont les adresses sont calculées à la fin. Seules les instructions utiles au compilateur
/// existent pour l'instant ; on en ajoutera au fil des besoins.
/// </summary>
public sealed class Z80Emitter
{
    readonly record struct Fixup(int Position, string Label, bool Relative, int Addend = 0);

    readonly List<byte> code = new();
    readonly Dictionary<string, int> labels = new();
    readonly List<Fixup> fixups = new();
    readonly Dictionary<string, string> fallbacks = new();

    /// <summary>Adresse de la première instruction dans la mémoire du CPC.</summary>
    public int Origin { get; }

    /// <summary>Nombre d'octets écrits jusqu'ici.</summary>
    public int Size => code.Count;

    /// <summary>Adresse d'une étiquette déjà placée, dans la mémoire du CPC (utile pour les tests).</summary>
    public int AddressOf(string label) =>
        labels.TryGetValue(label, out int position)
            ? Origin + position
            : throw new InvalidOperationException($"Étiquette inconnue : {label}");

    public Z80Emitter(int origin) => Origin = origin;

    /// <summary>Place une étiquette à l'endroit actuel.</summary>
    public void Label(string name)
    {
        if (!labels.TryAdd(name, code.Count))
            throw new InvalidOperationException($"Étiquette en double : {name}");
    }

    /// <summary>Étiquette à une adresse fixe de la mémoire du CPC, hors du code (D275 : zones des fichiers).</summary>
    public void Equate(string name, int address)
    {
        if (!labels.TryAdd(name, address - Origin))
            throw new InvalidOperationException($"Étiquette en double : {name}");
    }

    /// <summary>
    /// D276 : si l'étiquette name n'est placée par aucun module, elle vaudra l'étiquette fallback (par exemple : le ménage
    /// des textes, ou un RET seul quand le programme n'a pas de textes).
    /// </summary>
    public void Fallback(string name, string fallback) => fallbacks[name] = fallback;

    /// <summary>Vrai si l'étiquette existe déjà.</summary>
    public bool HasLabel(string name) => labels.ContainsKey(name);

    /// <summary>Donne un second nom à l'adresse d'une étiquette déjà placée.</summary>
    public void AliasLabel(string alias, string existing)
    {
        if (!labels.TryGetValue(existing, out int position))
            throw new InvalidOperationException($"Étiquette inconnue : {existing}");
        if (!labels.TryAdd(alias, position))
            throw new InvalidOperationException($"Étiquette en double : {alias}");
    }

    /// <summary>Écrit des octets tels quels.</summary>
    public void Bytes(params byte[] values) => code.AddRange(values);

    /// <summary>Écrit un bloc de données.</summary>
    public void Data(byte[] data) => code.AddRange(data);

    /// <summary>Réserve des octets initialisés à 0 (variables).</summary>
    public void Reserve(int count) => code.AddRange(new byte[count]);

    // ----- Instructions -----

    public void LdHlLabel(string label) { code.Add(0x21); AddAbsolute(label); }   // LD HL,étiquette
    public void LdHlImm(int value) { code.Add(0x21); AddWord(value); }             // LD HL,nombre
    public void LdDeImm(int value) { code.Add(0x11); AddWord(value); }             // LD DE,nombre
    public void LdAImm(int value) { code.Add(0x3E); code.Add((byte)value); }       // LD A,n
    public void LdBImm(int value) { code.Add(0x06); code.Add((byte)value); }       // LD B,n
    public void CpImm(int value) { code.Add(0xFE); code.Add((byte)value); }        // CP n

    public void LdHlMem(string label) { code.Add(0x2A); AddAbsolute(label); }      // LD HL,(étiquette)
    public void LdMemHl(string label) { code.Add(0x22); AddAbsolute(label); }      // LD (étiquette),HL
    public void LdAMem(string label) { code.Add(0x3A); AddAbsolute(label); }       // LD A,(étiquette)
    public void LdMemA(string label) { code.Add(0x32); AddAbsolute(label); }       // LD (étiquette),A

    public void LdAHl() => code.Add(0x7E);                                         // LD A,(HL)
    public void LdLA() => code.Add(0x6F);                                          // LD L,A
    public void LdHA() => code.Add(0x67);                                          // LD H,A
    public void LdHZero() { code.Add(0x26); code.Add(0x00); }                      // LD H,0
    public void LdAL() => code.Add(0x7D);                                          // LD A,L
    public void LdCA() => code.Add(0x4F);                                          // LD C,A
    public void LdAB() => code.Add(0x78);                                          // LD A,B
    public void LdAC() => code.Add(0x79);                                          // LD A,C

    public void PushHl() => code.Add(0xE5);                                        // PUSH HL
    public void PopHl() => code.Add(0xE1);                                         // POP HL
    public void PushDe() => code.Add(0xD5);                                        // PUSH DE
    public void PopDe() => code.Add(0xD1);                                         // POP DE
    public void PushBc() => code.Add(0xC5);                                        // PUSH BC
    public void PopBc() => code.Add(0xC1);                                         // POP BC

    public void AddHlDe() => code.Add(0x19);                                       // ADD HL,DE
    public void SbcHlDe() { code.Add(0xED); code.Add(0x52); }                      // SBC HL,DE
    public void ExDeHl() => code.Add(0xEB);                                        // EX DE,HL
    public void Bit7H() { code.Add(0xCB); code.Add(0x7C); }                        // BIT 7,H

    public void XorA() => code.Add(0xAF);                                          // XOR A
    public void SubL() => code.Add(0x95);                                          // SUB L
    public void SubH() => code.Add(0x94);                                          // SUB H
    public void SbcAA() => code.Add(0x9F);                                         // SBC A,A
    public void IncA() => code.Add(0x3C);                                          // INC A
    public void LdAH() => code.Add(0x7C);                                          // LD A,H
    public void LdLH() => code.Add(0x6C);                                          // LD L,H
    public void OrL() => code.Add(0xB5);                                           // OR L
    public void XorD() => code.Add(0xAA);                                          // XOR D
    public void XorE() => code.Add(0xAB);                                          // XOR E
    public void SrlH() { code.Add(0xCB); code.Add(0x3C); }                         // SRL H
    public void RrL() { code.Add(0xCB); code.Add(0x1D); }
    public void SraH() { code.Add(0xCB); code.Add(0x2C); }                          // SRA H (D235)                          // RR L
    public void Res7H() { code.Add(0xCB); code.Add(0xBC); }                        // RES 7,H
    public void RetC() => code.Add(0xD8);                                          // RET C
    public void RetNc() => code.Add(0xD0);                                         // RET NC
    public void LdBH() => code.Add(0x44);                                          // LD B,H
    public void LdHE() => code.Add(0x63);                                          // LD H,E
    public void LdCL() => code.Add(0x4D);                                          // LD C,L
    public void LdLC() => code.Add(0x69);                                          // LD L,C
    public void LdBA() => code.Add(0x47);
    public void LdBL() => code.Add(0x45);                                          // LD B,L (D092)
    public void OrH() => code.Add(0xB4);                                           // OR H (D092)
    public void LdIxImm(int value) { code.Add(0xDD); code.Add(0x21); code.Add((byte)value); code.Add((byte)(value >> 8)); }   // LD IX,nn (D089)
    public void AddIxSp() { code.Add(0xDD); code.Add(0x39); }                      // ADD IX,SP (D089)
    public void LdCB() => code.Add(0x48);                                          // LD C,B (D086)                                          // LD B,A
    public void LdEA() => code.Add(0x5F);                                          // LD E,A
    public void OrE() => code.Add(0xB3);                                           // OR E
    public void SubE() => code.Add(0x93);                                          // SUB E
    public void SubD() => code.Add(0x92);                                          // SUB D
    public void DecA() => code.Add(0x3D);                                          // DEC A
    public void DecC() => code.Add(0x0D);                                          // DEC C
    public void Scf() => code.Add(0x37);                                           // SCF
    public void Rla() => code.Add(0x17);                                           // RLA
    public void RlC() { code.Add(0xCB); code.Add(0x11); }                          // RL C
    public void RlD() { code.Add(0xCB); code.Add(0x12); }                          // RL D
    public void RlE() { code.Add(0xCB); code.Add(0x13); }                          // RL E (D142)
    public void SlaE() { code.Add(0xCB); code.Add(0x23); }                         // SLA E
    public void Bit7D() { code.Add(0xCB); code.Add(0x7A); }                        // BIT 7,D
    public void Bit0B() { code.Add(0xCB); code.Add(0x40); }                        // BIT 0,B
    public void Bit1B() { code.Add(0xCB); code.Add(0x48); }                        // BIT 1,B
    public void AddHlHl() => code.Add(0x29);                                       // ADD HL,HL
    public void AddHlBc() => code.Add(0x09);                                       // ADD HL,BC
    public void AdcHlHl() { code.Add(0xED); code.Add(0x6A); }                      // ADC HL,HL
    public void LdAD() => code.Add(0x7A);                                          // LD A,D
    public void LdDA() => code.Add(0x57);                                          // LD D,A
    public void XorImm(int value) { code.Add(0xEE); code.Add((byte)value); }       // XOR n
    public void AdcHlDe() { code.Add(0xED); code.Add(0x5A); }                      // ADC HL,DE
    public void OrA() => code.Add(0xB7);                                           // OR A
    public void IncHl() => code.Add(0x23);                                         // INC HL
    public void AndImm(int value) { code.Add(0xE6); code.Add((byte)value); }                            // AND n
    public void AddAImm(int value) { code.Add(0xC6); code.Add((byte)value); }                           // ADD A,n
    public void AddAA() => code.Add(0x87);                                                              // ADD A,A
    public void AddAB() => code.Add(0x80);                                                              // ADD A,B
    public void AddAC() => code.Add(0x81);                                                              // ADD A,C
    public void AndE() => code.Add(0xA3);                                                               // AND E
    public void AndC() => code.Add(0xA1);                                                               // AND C (D109)
    public void AndAHl() => code.Add(0xA6);                                                             // AND (HL)
    public void Cpl() => code.Add(0x2F);                                                                // CPL
    public void LdLZero() { code.Add(0x2E); code.Add(0x00); }                                           // LD L,0
    public void LdDZero() { code.Add(0x16); code.Add(0x00); }                                           // LD D,0
    public void LdAE() => code.Add(0x7B);                                                               // LD A,E
    public void LdHlA() => code.Add(0x77);                                                              // LD (HL),A
    public void PushAf() => code.Add(0xF5);                                                             // PUSH AF
    public void RetNz() => code.Add(0xC0);                                                              // RET NZ
    public void SrlA() { code.Add(0xCB); code.Add(0x3F); }                                              // SRL A
    public void SrlD() { code.Add(0xCB); code.Add(0x3A); }                                              // SRL D
    public void SrlE() { code.Add(0xCB); code.Add(0x3B); }                                              // SRL E
    public void RrE() { code.Add(0xCB); code.Add(0x1B); }                                               // RR E
    public void CpB() => code.Add(0xB8);                                                                // CP B
    public void AndD() => code.Add(0xA2);                                                               // AND D
    public void SubC() => code.Add(0x91);                                                               // SUB C
    public void JrCLabel(string label) => Relative(0x38, label);                                        // JR C,étiquette
    public void PopAf() => code.Add(0xF1);                                                              // POP AF
    public void AddAL() => code.Add(0x85);                                                              // ADD A,L
    public void AdcAImm(int value) { code.Add(0xCE); code.Add((byte)value); }                           // ADC A,n
    // Tableaux (D058)
    public void LdDeLabel(string label) { code.Add(0x11); AddAbsolute(label); }
    public void LdBcLabel(string label) { code.Add(0x01); AddAbsolute(label); }                 // LD BC,étiquette (D243)                 // LD DE,étiquette
    public void LdBcImm(int value) { code.Add(0x01); AddWord(value); }                           // LD BC,nombre
    public void LdEImm(int value) { code.Add(0x1E); code.Add((byte)value); }                     // LD E,n
    public void CallZLabel(string label) { code.Add(0xCC); AddAbsolute(label); }                 // CALL Z,étiquette
    public void CallNzLabel(string label) { code.Add(0xC4); AddAbsolute(label); }                // CALL NZ,étiquette (D079)
    public void LdMemSp(string label) { code.Add(0xED); code.Add(0x73); AddAbsolute(label); }    // LD (étiquette),SP (D080)
    public void LdSpMem(string label) { code.Add(0xED); code.Add(0x7B); AddAbsolute(label); }    // LD SP,(étiquette) (D080)
    public void Di() => code.Add(0xF3);                                                          // DI (D079)
    public void Ei() => code.Add(0xFB);                                                          // EI (D079)
    public void IncDe() => code.Add(0x13);                                                       // INC DE
    public void DecDe() => code.Add(0x1B);                                                       // DEC DE
    public void DecBc() => code.Add(0x0B);                                                       // DEC BC
    public void DecHl() => code.Add(0x2B);                                                       // DEC HL
    public void LdADe() => code.Add(0x1A);                                                       // LD A,(DE)
    public void StoreHlImm(int value) { code.Add(0x36); code.Add((byte)value); }                 // LD (HL),n
    public void StoreHlD() => code.Add(0x72);                                                    // LD (HL),D
    public void StoreHlE() => code.Add(0x73);                                                    // LD (HL),E
    public void LoadBFromHl() => code.Add(0x46);                                                 // LD B,(HL)
    public void LoadCFromHl() => code.Add(0x4E);                                                 // LD C,(HL)
    public void LoadHFromHl() => code.Add(0x66);                                                 // LD H,(HL)
    public void LoadLFromHl() => code.Add(0x6E);                                                 // LD L,(HL)
    public void LdDH() => code.Add(0x54);                                                        // LD D,H
    public void LdEL() => code.Add(0x5D);                                                        // LD E,L
    public void OrMemHl() => code.Add(0xB6);                                                     // OR (HL)
    public void OrB() => code.Add(0xB0);                                                         // OR B
    public void OrC() => code.Add(0xB1);                                                         // OR C
    public void SbcHlBc() { code.Add(0xED); code.Add(0x42); }                                    // SBC HL,BC
    public void Ldir() { code.Add(0xED); code.Add(0xB0); }                                       // LDIR
    // DATA, READ (D059)
    public void LoadDFromHl() => code.Add(0x56);                                                 // LD D,(HL)
    public void LoadEFromHl() => code.Add(0x5E);                                                 // LD E,(HL)
    public void Word(string label) => AddAbsolute(label);                                        // DW étiquette
    public void Word(int value) => AddWord(value);                                               // DW nombre
    // Lot D (D060)
    public void OrD() => code.Add(0xB2);                                                         // OR D
    public void Bit0E() { code.Add(0xCB); code.Add(0x43); }                                      // BIT 0,E
    // Textes (lot E, D062)
    public void StoreHlC() => code.Add(0x71);                                                    // LD (HL),C
    public void AddAMemHl() => code.Add(0x86);                                                   // ADD A,(HL)
    public void AdcAMemHl() => code.Add(0x8E);                                                   // ADC A,(HL) (D139)
    public void SbcAMemHl() => code.Add(0x9E);                                                   // SBC A,(HL) (D139)
    public void CpMemHl() => code.Add(0xBE);                                                     // CP (HL)
    public void DecD() => code.Add(0x15);                                                        // DEC D (D109)
    public void DecB() => code.Add(0x05);                                                        // DEC B
    public void IncB() => code.Add(0x04);                                                        // INC B (D084)
    public void IncC() => code.Add(0x0C);                                                        // INC C
    public void LdCImm(int value) { code.Add(0x0E); code.Add((byte)value); }                     // LD C,n
    public void Lddr() { code.Add(0xED); code.Add(0xB8); }                                       // LDDR
    public void LdMemDe(string label) { code.Add(0xED); code.Add(0x53); AddAbsolute(label); }    // LD (étiquette),DE
    // Fonctions de textes (D063)
    public void CpC() => code.Add(0xB9);                                                         // CP C
    public void SubB() => code.Add(0x90);                                                        // SUB B
    public void StoreDeA() => code.Add(0x12);                                                    // LD (DE),A
    public void SubImm(int value) { code.Add(0xD6); code.Add((byte)value); }                     // SUB n
    public void LdBC() => code.Add(0x41);                                                        // LD B,C
    public void IncH() => code.Add(0x24);                                                        // INC H (D076)
    public void LdHB() => code.Add(0x60);                                                        // LD H,B
    public void LdLB() => code.Add(0x68);                                                        // LD L,B (D065)

    public void LdDeMem(string label) { code.Add(0xED); code.Add(0x5B); AddAbsolute(label); }           // LD DE,(étiquette)
    // D241 : entiers longs, 4 octets (les 2 du haut à étiquette + 2)
    public void LdHlMemAt(string label, int addend) { code.Add(0x2A); AbsoluteWord(label, addend); }            // LD HL,(étiquette+n)
    public void LdMemHlAt(string label, int addend) { code.Add(0x22); AbsoluteWord(label, addend); }            // LD (étiquette+n),HL
    public void LdDeMemAt(string label, int addend) { code.Add(0xED); code.Add(0x5B); AbsoluteWord(label, addend); }   // LD DE,(étiquette+n)
    public void LdMemDeAt(string label, int addend) { code.Add(0xED); code.Add(0x53); AbsoluteWord(label, addend); }   // LD (étiquette+n),DE
    public void LdAMemAt(string label, int addend) { code.Add(0x3A); AbsoluteWord(label, addend); }             // LD A,(étiquette+n)
    public void StoreHlB() => code.Add(0x70);                                                    // LD (HL),B
    public void LdBcMemAt(string label, int addend) { code.Add(0xED); code.Add(0x4B); AbsoluteWord(label, addend); }   // LD BC,(étiquette+n)
    public void AdcHlBc() { code.Add(0xED); code.Add(0x4A); }      // ADC HL,BC

    // Nombres à virgule (lot F1b, D068)
    public void SlaMemHl() { code.Add(0xCB); code.Add(0x26); }                                   // SLA (HL)
    public void RlMemHl() { code.Add(0xCB); code.Add(0x16); }                                    // RL (HL)
    public void SrlMemHl() { code.Add(0xCB); code.Add(0x3E); }                                   // SRL (HL)
    public void RrMemHl() { code.Add(0xCB); code.Add(0x1E); }                                    // RR (HL)
    public void IncMemHl() => code.Add(0x34);                                                    // INC (HL)
    public void DecMemHl() => code.Add(0x35);                                                    // DEC (HL)
    public void XorMemHl() => code.Add(0xAE);                                                    // XOR (HL)
    public void LdLE() => code.Add(0x6B);                                                        // LD L,E (D069)
    public void AddAD() => code.Add(0x82);                                                       // ADD A,D
    public void AddAE() => code.Add(0x83);                                                       // ADD A,E
    public void OrImm(int value) { code.Add(0xF6); code.Add((byte)value); }                      // OR n

    public void Ret() => code.Add(0xC9);                                           // RET
    public void RetZ() => code.Add(0xC8);                                          // RET Z
    public void CallAddress(int address) { code.Add(0xCD); AddWord(address); }     // CALL adresse
    public void CallLabel(string label) { code.Add(0xCD); AddAbsolute(label); }    // CALL étiquette
    public void JpAddress(int address) { code.Add(0xC3); AddWord(address); }       // JP adresse
    public void JpLabel(string label) { code.Add(0xC3); AddAbsolute(label); }      // JP étiquette
    public void JpNcLabel(string label) { code.Add(0xD2); AddAbsolute(label); }    // JP NC,étiquette
    public void JpCLabel(string label) { code.Add(0xDA); AddAbsolute(label); }     // JP C,étiquette
    public void JpZLabel(string label) { code.Add(0xCA); AddAbsolute(label); }     // JP Z,étiquette
    public void JpMLabel(string label) { code.Add(0xFA); AddAbsolute(label); }     // JP M,étiquette (D214)
    public void JpNzLabel(string label) { code.Add(0xC2); AddAbsolute(label); }    // JP NZ,étiquette
    public void JpHl() => code.Add(0xE9);                                          // JP (HL)
    public void InAC() { code.Add(0xED); code.Add(0x78); }                         // IN A,(C)
    public void OutCA() { code.Add(0xED); code.Add(0x79); }                        // OUT (C),A
    public void JpPeLabel(string label) { code.Add(0xEA); AddAbsolute(label); }    // JP PE,étiquette

    /// <summary>JR étiquette : saut relatif, de -128 à +127 octets.</summary>
    public void JrLabel(string label) => Relative(0x18, label);

    public void JrZLabel(string label) => Relative(0x28, label);                   // JR Z,étiquette
    public void JrNzLabel(string label) => Relative(0x20, label);                  // JR NZ,étiquette
    public void JrNcLabel(string label) => Relative(0x30, label);                  // JR NC,étiquette
    public void DjnzLabel(string label) => Relative(0x10, label);                  // DJNZ étiquette

    void Relative(byte opcode, string label)
    {
        code.Add(opcode);
        fixups.Add(new Fixup(code.Count, label, true));
        code.Add(0);
    }

    // ----- Résultat -----

    /// <summary>Calcule toutes les adresses et renvoie le code final.</summary>
    public byte[] ToBytes()
    {
        byte[] result = code.ToArray();

        foreach (Fixup f in fixups)
        {
            if (!labels.TryGetValue(f.Label, out int target) &&
                !(fallbacks.TryGetValue(f.Label, out string? other) && labels.TryGetValue(other, out target)))
                throw new InvalidOperationException($"Étiquette inconnue : {f.Label}");

            target += f.Addend;                 // étiquette + décalage (assembleur des bibliothèques, D145)
            if (f.Relative)
            {
                int offset = target - (f.Position + 1);
                if (offset < -128 || offset > 127)
                    throw new InvalidOperationException($"Saut trop long vers {f.Label} ({offset} octets).");
                result[f.Position] = (byte)(sbyte)offset;
            }
            else
            {
                int address = Origin + target;
                result[f.Position] = (byte)(address & 0xFF);
                result[f.Position + 1] = (byte)((address >> 8) & 0xFF);
            }
        }

        return result;
    }

    void AddWord(int value)
    {
        code.Add((byte)(value & 0xFF));
        code.Add((byte)((value >> 8) & 0xFF));
    }

    /// <summary>Deux octets : l'adresse de l'étiquette plus un décalage (DW TABLE+2, LD HL,TABLE+2 ; D145).</summary>
    public void AbsoluteWord(string label, int addend)
    {
        fixups.Add(new Fixup(code.Count, label, false, addend));
        code.Add(0);
        code.Add(0);
    }

    /// <summary>Un octet : le décalage d'un saut relatif (JR, DJNZ) vers l'étiquette plus un décalage (D145).</summary>
    public void RelativeByte(string label, int addend)
    {
        fixups.Add(new Fixup(code.Count, label, true, addend));
        code.Add(0);
    }

    void AddAbsolute(string label)
    {
        fixups.Add(new Fixup(code.Count, label, false));
        code.Add(0);
        code.Add(0);
    }
}
