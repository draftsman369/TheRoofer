# Intervention après un orage

## Parcours jouable
Mme Martin signale une infiltration dans la chambre. Le joueur examine le plafond puis les traces dans les combles, prépare son équipement et inspecte le toit.
Deux défauts sont regroupés près du pignon avant : une tuile fissurée à remplacer et une tuile décalée intacte à conserver. Une tuile avec usure superficielle sert de comparaison et ne compte pas comme défaut.

## Lot réparation et remise au client
- Clic / E : inspection immédiate, rotation à la souris sans clic.
- Le diagnostic distingue remplacement et remise en place. Le relevé des deux défauts précède le travail.
- La même barre d’action lance le dégagement : un outil visible soulève la tuile, puis le support reste exposé.
- Examiner les liteaux et la sous-couverture avant de poser. Dans ce scénario, aucun dommage supplémentaire n’est visible.
- Tuile fissurée : une tuile neuve de profil compatible est nécessaire.
- Tuile décalée : reposer la tuile conservée, sans prélever de matériau. Un éventuel stock transporté reste dans l’inventaire.
- Pose inchangée : clic maintenu et déplacement, molette pour tourner, E pour confirmer l’alignement ; Échap annule sans perdre le matériau ni le contrôle du support.
- Contrôler les deux poses, rapporter les matériaux inutilisés et ranger les outils.
- L’objectif conduit alors à Mme Martin. Le bilan reflète le remplacement et la remise en place. E termine la remise au client ; Échap permet de reprendre plus tard. Le panneau ne termine plus automatiquement ce scénario.

## Présentation et limites
Consignes courtes en français, TextMesh Pro, objectif unique. Le chef observe et répond sur demande. Le tutoriel conserve son remplacement simple et guidé.
Les intérieurs, la propriétaire et l’outil restent provisoires. Des transitions masquées relient la cour, la chambre et les combles.
Les gestes et le support sont une représentation de prototype, pas une procédure métier validée pour un système de toiture précis. Aucun test d’étanchéité ni écoulement simulé n’est implémenté.

## Vérification
RoofingJobSmokeTest couvre les deux diagnostics, l’outil, les supports, la réutilisation sans consommation, mauvais profil, annulation et reprise de pose, contrôles, rangement, descente, bilan annulé/confirmé et réinitialisation.
LeakScenarioSmokeTest couvre l’enquête et ses accès.
TutorialCoachSmokeTest couvre le tutoriel guidé.
Les composants de test ne sont pas enregistrés dans les scènes.

## Suite
Validation des gestes par un professionnel sur un système de toiture défini ; adaptation narrative du tutoriel ; art et animations définitifs ; évaluation plus fine des décisions du joueur.
