# SOUND, SQ

**Rôle :** SOUND joue un son sur un ou plusieurs canaux ; SQ dit où en est un canal.

**Écriture :**

```
SOUND canal, période [, durée [, volume [, enveloppe de volume [, enveloppe de ton [, bruit]]]]]
SQ(canal)
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `canal` | 1 canal A, 2 canal B, 4 canal C (additionnés : 3 = A et B) ; + 8, 16, 32 : rendez-vous avec A, B, C ; + 64 : son retenu (voir RELEASE) ; + 128 : vide la file du canal | 1 à 255 |
| `période` | la hauteur : plus le nombre est petit, plus le son est aigu (478 : le do du milieu, 284 : le la) ; 0 = pas de note (bruit seul) | 0 à 4095 |
| `durée` | en centièmes de seconde (20 au départ) ; négative : l'enveloppe de volume est rejouée autant de fois | -32768 à 32767 |
| `volume` | 0 (rien) à 15 (fort) ; 12 au départ | 0 à 15 |
| `enveloppe de volume`, `enveloppe de ton` | numéro d'une enveloppe ENV ou ENT | 0 à 15 |
| `bruit` | ajoute un souffle (période du bruit) | 0 à 31 |

## Ce qu'il faut savoir

- Chaque canal a une file de 4 sons en attente : le programme continue pendant que le son joue ; quand la file est pleine, SOUND attend.
- SQ(canal) (canal 1, 2 ou 4) : les 3 premiers bits donnent la place libre dans la file ; +8, +16, +32 : en attente d'un rendez-vous ; +64 : retenu ; +128 : en train de jouer.
- Les effets sonores ★ (VROOM, BOOM, SHOT, FALL, WAVE) prennent des numéros d'enveloppes ENV et ENT parmi ceux que votre programme n'utilise pas : si le programme en écrit trop, le compilateur dit lesquels sont encore libres.

## Exemple

```basic
10 REM SOUND : une gamme, puis un accord sur les trois canaux
20 MODE 1:RESTORE
30 FOR I=1 TO 8:READ P:SOUND 1,P,25,12:NEXT
40 SOUND 1+16+32,478,100,12:SOUND 2+8+32,379,100,12:SOUND 4+8+16,319,100,12
50 PRINT "GAMME, PUIS UN ACCORD"
60 DATA 478,426,379,358,319,284,253,239
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** le message ; vous entendrez une gamme do ré mi fa sol la si do, puis un accord de trois notes qui partent ensemble.

## Sur la cartouche GX4000

Oui.

## Voir aussi

ENV, ENT, RELEASE, ON SQ GOSUB, VROOM ★, BOOM ★.
