# Outils et personnages — lot 1

Implémenté dans Tutorial, Level02 et CityRooferDemo :
- Ceinture TMP à cinq emplacements : mains, lève-tuile, brosse, pince, marteau.
- Touches physiques 1 à 5 (sans Maj sur AZERTY), pavé numérique et flèches gauche/droite.
- Apparition après récupération de la caisse ; masquage pendant les conversations, inspections et la pose.
- La molette reste réservée à la rotation lors de la pose.
- Modèles équipés avec transition courte et icônes ; pince et marteau issus de Workplace Tools.
- Modèles CityPeople pour le superviseur et Mme Martin, animations attente/marche. Le superviseur utilise le bras du squelette pour pointer.
- Le lève-tuile et la brosse restent raccordés aux gestes du chantier ville.

À réaliser dans les prochains lots :
- Fixations visibles et gestes adaptés à un système de tuile déterminé.
- Usage fonctionnel de la pince et du marteau ; ils sont pour l'instant sélectionnables uniquement.
- Modèle spécialisé de marteau si nécessaire : les deux marteaux du pack sont génériques.
- Leçons dédiées aux gestes d'outillage dans le tutoriel.
- Bras/mains du joueur avec prises adaptées ; le modèle équipé est actuellement présenté en vue subjective sans bras.
- Animations de démonstration des outils par le superviseur.

Validation : 37 contrôles de scénario ville, 28 de tutoriel, 13 de ceinture/personnages réussis. Contrôles automatisés via API de sélection ; ressenti des touches sur clavier AZERTY à confirmer en session utilisateur.
