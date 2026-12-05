# ON SQ GOSUB

**Rôle :** appelle un sous-programme dès qu'un canal sonore a une place libre dans sa file : pour jouer une musique sans arrêter le programme.

**Écriture :**

```
ON SQ(canal) GOSUB numéro de ligne
```

## Ce qu'il faut savoir

- `canal` : 1, 2 ou 4.
- Le sous-programme n'est appelé qu'une fois : il doit refaire ON SQ pour être rappelé, comme sur le CPC.
- L'appel se fait entre deux instructions ; DI le retient, EI le permet de nouveau.

## Exemple

```basic
10 REM ON SQ GOSUB : une musique qui tourne pendant que le programme compte
20 MODE 1:RESTORE:N=0
30 ON SQ(1) GOSUB 100
40 N=N+1:LOCATE 1,3:PRINT "LE PROGRAMME COMPTE :";N
50 IF INKEY(47)<>0 THEN 40
60 WHILE INKEY(47)=0:WEND
70 GOTO 20
100 READ P:IF P=0 THEN RESTORE:READ P
110 SOUND 1,P,20,12
120 ON SQ(1) GOSUB 100
130 RETURN
140 DATA 478,379,319,379,0
```

**Ce que vous verrez :** un nombre qui grandit sans s'arrêter ; vous entendrez en même temps quatre notes qui se répètent. ESPACE recommence.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SOUND, SQ, EVERY, DI.
