# État du plan convenu

## Réalisé
- Contrôleur à la première personne, sans saut.
- Inspection flottante, rotation à la souris sans clic et actions intégrées à l'inspection.
- Pose par glisser, rotation à la molette et aide à l'alignement.
- Interfaces et consignes françaises en TextMesh Pro.
- Premier chantier conservé comme tutoriel.
- Deuxième chantier : enquête sur une infiltration après orage (propriétaire, chambre, combles), diagnostic d’une tuile fissurée et d’une tuile déplacée, comparaison avec une usure sans défaut, réparation et rangement. Voir ScenarioInfiltration.md.
- Transitions entre niveaux et possibilités de rejouer.
- Environnement enrichi avec maisons et accessoires.
- Navigation limitée à l'objectif courant, sans repères directionnels automatiques.

## Lot superviseur livré
- Personnage provisoire près de l'établi dans les deux scènes.
- Interaction par clic / E, dialogue fermé par bouton ou Échap.
- Questions : mission, prochaine étape, choix de tuile, bilan du travail, indice.
- Réponses déterministes liées à l'état réel de la mission.
- Tutoriel : conduite automatique des étapes avec démonstration visuelle. Chantier 2 : dialogue uniquement à la demande.
- Aucune modification de progression ou d'inventaire par les réponses.
- Vérification de l'interaction, verrouillage/restauration des commandes et contexte des réponses.

Il s'agit d'un superviseur scripté hors ligne, sans modèle génératif ni reconnaissance vocale.

## Reste à valider
- Durée et difficulté auprès de joueurs : cibles proposées de 3–5 minutes pour le tutoriel et 10–15 minutes pour le chantier 2, non mesurées.
- Relecture des indications métier par un formateur qualifié.
- Retours utilisateurs sur lisibilité, rythme et utilité du superviseur.

## Évolutions possibles, non engagées
- Modèle et animations définitifs du superviseur.
- Voix française et sous-titres.
- Questions libres via une IA générative, limitée à un corpus pédagogique validé.
- Nouveaux types de défauts et chantiers, après validation de la boucle actuelle.

Ce document récapitule les décisions de cette conversation et l'état du prototype ; il ne constitue pas une validation exhaustive du GDD original.

Le lot tutoriel guidé est implémenté : dix étapes contextuelles, déplacement et geste de désignation du superviseur, validation liée aux actions du joueur.

## Lot réparation et bilan client
Deux traitements : remplacer la tuile fissurée et remettre en place la tuile intacte déplacée. Dégagement animé, examen des supports, pose avec les contrôles existants, contrôles finaux puis rangement et bilan à Mme Martin. Le tutoriel garde sa mécanique simple. Voir ScenarioInfiltration.md.

## Démo SimplePoly City
CityRooferDemo : toiture plate, avaloir et membrane, grattoir/brosse/rouleau pilotés à la souris. Voir CityRoofDemo.md.


## Orientation retenue — démo ville après l’orage
Le scénario de toiture-terrasse est remplacé dans CityRooferDemo par la fuite de Mme Martin : indices intérieurs, diagnostic, remplacement de la tuile fissurée et repose de la tuile déplacée. Le lève-tuile et la brosse demandent des gestes à la souris ; la pose conserve ses commandes existantes. Vérification : 37 contrôles de scénario ville et 28 contrôles de régression du tutoriel réussis. Voir CityRoofDemo.md.
