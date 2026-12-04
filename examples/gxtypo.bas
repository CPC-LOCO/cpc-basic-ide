10 REM INPUT TYPO et ACCEPT TYPO sur la cartouche GX4000 (D256) : saisie a la manette dans le bloc
20 MODE 1:INK 0,1:INK 1,24:INK 2,0:INK 3,6:BORDER 1
30 LOCATE 1,2:PRINT "INPUT TYPO A LA MANETTE"
40 LOCATE 1,4:PRINT "Haut/bas : lettre   Tir 2 : groupe"
50 LOCATE 1,5:PRINT "Droite : ecrire     Gauche : effacer"
60 LOCATE 1,6:PRINT "Tir 1 : valider"
70 GRAPHICS PEN 1
80 BLOC 16,72,288,64,2
90 INPUT TYPO "Votre prenom";P$
100 TYPO "Bonjour "+P$+" !"
110 ACCEPT TYPO "0123456789",2,"Votre age";A
120 TYPO "Dans 10 ans, vous aurez"+STR$(A+10)+" ans."
130 LOCATE 1,25:PRINT "FIN DE L ESSAI";
