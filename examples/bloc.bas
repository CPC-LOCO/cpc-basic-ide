10 ' BLOC ET TYPO (D254) : TYPO ECRIT DANS LE BLOC COMME PRINT DANS UNE FENETRE
20 MODE 1:INK 0,1:INK 1,24:INK 2,0:INK 3,6:BORDER 1
30 PRINT "BLOC ET TYPO"
40 GRAPHICS PEN 1
50 BLOC 16,48,288,64,2
60 TYPO "Bonjour ! Ce bloc fait 36 caracteres sur 8 lignes."
70 TYPO "Chaque TYPO passe a la ligne, comme PRINT."
80 TYPO "Avec un point-virgule, ";
90 TYPO "on reste sur la meme ligne."
100 TYPO "Une ligne trop longue pour le bloc continue toute seule sur la ligne suivante, sans deborder."
110 GOSUB 500
120 FOR I=1 TO 12:TYPO "Ligne"+STR$(I)+" : le bloc remonte quand il est plein.":NEXT
130 GOSUB 500
140 GRAPHICS PEN 3:TYPO "Ici, en x 0 et y 56 : la derniere ligne du bloc.",0,56
150 GOSUB 500
160 GOTO 20
500 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
510 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
520 LOCATE 1,25:PRINT SPACE$(20);:RETURN
