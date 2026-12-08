# CPC BASIC IDE 0.12.0 (version de test)

Éditeur coloré et compilateur pour un BASIC évolué, dérivé du Locomotive BASIC, qui crée des programmes en langage machine pour Amstrad CPC et pour la console GX4000. Windows 64 bits, rien à installer.

## Nouveautés depuis 0.11.0

**Langage : PACK et UNPACK** (d'après le compacteur de zones d'écran de RetroPoke, 2020)
- `PACK "NOM", adresse` compacte tout l'écran dans un fichier ; `PACK "NOM", adresse, longueur`, un morceau de mémoire ; `PACK "NOM", adresse, x, y, largeur, hauteur`, un rectangle de l'écran (points du MODE, coin en haut à gauche, comme BOX).
- `UNPACK "NOM"` remet l'image d'un coup à sa place ; `UNPACK "NOM", adresse, x, y` la pose ailleurs.
- Un dessin en deux ou trois couleurs devient souvent dix fois plus petit (l'écran du coloriage : 2 933 octets au lieu de 16 000).
- Les fichiers d'UNPACK posés dans le dossier du programme sont mis tout seuls sur la disquette, la cassette ou la cartouche (F5, Ctrl+F5). UNPACK marche aussi sur la cartouche GX4000.
- Nouveaux mots réservés : `PACK`, `UNPACK`. Page de la bible : PACK, UNPACK.

**Éditeur de bruitages** (menu Outils)
- Canaux, note ou période, durée, volume, bruit ; **Écouter** joue le son tout de suite sur le PC, comme la puce du CPC.
- Le volume qui change (ENV) et la hauteur qui change (ENT), avec leurs courbes et des modèles tout prêts (s'éteint, monte, coup sec, sirène, vibrato...).
- Un bruitage de plusieurs sons : sur un même canal ils se suivent, sur des canaux différents ils jouent ensemble.
- **Ajouter au programme** écrit les lignes ENV, ENT et SOUND ; **Reprendre la ligne du curseur** relit un son déjà écrit.
- À savoir : le manuel du CPC annonce des fréquences une octave trop haut (125000 / période) ; la puce joue 62500 / période, et l'éditeur aussi.

**Exemple pour les fêtes**
- Le coloriage de Noël en deux programmes : `noeldess.bas` dessine les contours et fait `NOEL.CMP` (PACK) ; `noel.bas` l'affiche d'un coup (UNPACK) : 15 Ko à charger au lieu de 25.
- Message : les touches tapées avant le clic sont oubliées, 17 lettres par ligne, ENTRÉE sur une ligne vide le finit, et il est centré ; la ligne du bas dit quelles touches utiliser.

## Somme de contrôle
SHA256 de `CpcBasic-0.12.0-win-x64.zip` : `8d99f45ba1a2293bbbc4544a4bb50073819cf3abdc063e77a6ba89a5d8a47c02`
