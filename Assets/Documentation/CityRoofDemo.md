# Démo ville — Après l’orage

Scène : Assets/Scenes/CityRooferDemo.unity.

Le décor SimplePoly City accueille le scénario de fuite chez Mme Martin : entretien avec la propriétaire, observation de la chambre et des combles, diagnostic en toiture, remplacement de la tuile fissurée et repose de la tuile déplacée intacte.

La scène utilise CityStorm.asset avec handsOnTools activé. Le tutoriel et Level02 gardent leur configuration existante.

## Gestes et commandes
- Cliquer une tuile ouvre son inspection ; la souris la fait tourner. E lance l’action disponible.
- Dégagement : choisir le lève-tuile avec 1, maintenir le clic et déplacer l’outil sur le bord inférieur.
- Support : choisir la brosse avec 2 et brosser les trois zones de poussière.
- Le mauvais outil, l’absence de mouvement et un geste hors de la zone ne font pas progresser le travail.
- Échap quitte le travail en conservant la progression.
- Pose : clic maintenu et souris pour déplacer ; molette pour orienter ; E pour confirmer l’alignement.
- Contrôler les deux réparations, ranger les outils et matériaux, puis rendre compte à Mme Martin.

Textes français et TextMeshPro. Les outils restent des modèles simples. La maison d’intervention est la toiture jouable existante, intégrée au quartier du pack ; la scène source du pack reste intacte.

## Vérification
CityStormSmokeTest vérifie la séquence complète, les deux traitements, les outils, l’annulation, la pose, le rangement et la restitution. Les tests de logique ne remplacent pas une évaluation du ressenti à la souris.
