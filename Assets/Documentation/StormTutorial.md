# Tutoriel — Après l’orage

Scène : Assets/Scenes/Tutorial.unity.
Le tutoriel est maintenant le cas de fuite après l’orage, avec les deux défauts de tuiles et les gestes manuels. L’ancien exercice est conservé dans Assets/Scenes/Archive/OriginalTutorial.unity.

Déroulement :
1. Écouter Mme Martin.
2. Examiner la chambre, puis les traces dans les combles.
3. Revenir dans la cour, prendre les protections et les outils.
4. Monter et diagnostiquer les deux tuiles.
5. Apprendre à choisir le lève-tuile (2 ou flèches) et à travailler au bord indiqué.
6. Choisir la brosse (3 ou flèches), dégager le support et le vérifier.
7. Choisir une tuile neuve compatible pour la fissure ; conserver la tuile déplacée.
8. Positionner à la souris, orienter à la molette et confirmer avec E.
9. Contrôler, ranger et présenter le bilan à Mme Martin.
10. Continuer vers CityRooferDemo, sans accompagnement automatique.

Le chef accompagne les changements de pièce et l’accès au toit. Une phrase française à la fois explique l’action courante ; un repère local indique la cible. Les annulations et mauvais outils ne font pas avancer le travail.

Architecture : guidedStorm active le coaching indépendamment de tutorial, qui contrôle encore les anciennes règles simplifiées. handsOnTools active les gestes de travail.
Le marteau et la pince restent sélectionnables mais leurs opérations sur les fixations ne sont pas encore implémentées ; ce tutoriel enseigne les gestes actuellement fonctionnels.

Validation : StormTutorialSmokeTest, 53 contrôles réussis, y compris les accès intérieurs, les indications sur les outils, les deux réparations, le rangement, la restitution et le passage au chantier autonome.

Accompagnement corrigé : attente au-delà de 3,5 m, reprise sous 2,4 m, arrêt pendant les interactions et rotation vers la marche. Le squelette reste entièrement piloté par Animator ; le repère visuel remplace le pointage procédural du bras.
