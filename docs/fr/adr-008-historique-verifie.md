# ADR-008 — Réponses fondées uniquement sur l’historique humain vérifié
Statut : règle métier confirmée par le propriétaire.

## Décision
Pour toute question, rechercher dans l'historique commun des questions/réponses. Si et seulement si une source pertinente et explicitement vérifiée existe, retourner le texte de la réponse humaine vérifiée avec son identifiant et sa date de vérification. La voie automatique ne produit jamais de nouvelle réponse, ne complète pas une réponse et ne transforme pas une proposition humaine non vérifiée en fait. Si aucune source suffisamment fiable n'existe, créer/réutiliser une demande en attente d'expertise humaine. Une proposition doit ensuite passer par une revue humaine précise; rejet réouvre la demande. Les réponses historiques importées sans preuve de vérification restent non éligibles.

## Premier incrément
Recherche exacte sur question canonique Unicode/casse; résultat déterministe et extractif, pas de modèle génératif utilisé. Le domaine n'a pas de dépendance IA. API renvoie verified_history, pending_human ou pending_verification; answer est nul pour les deux derniers états. La validation porte sur une révision unique. Le SDK rejette un résultat non conforme.

## Extension future de recherche sémantique — exigence de sûreté
Le composant IA peut classer des candidats (embeddings, moteur de recherche hybride) uniquement parmi les sources vérifiées et que l'utilisateur est autorisé à lire. Il ne doit pas avoir le droit d'écrire ou d'approuver. Un rapprochement sémantique n'est pas une preuve d'équivalence : seuils à calibrer sur données annotées, détection de contradiction, désambiguïsation et validation humaine pour les équivalences risquées. Si doute, abstention. Le rendu doit rester extractif et pointer aux sources; une synthèse éventuelle doit être soumise à une preuve d'appui par assertion et à une validation approuvée. Le texte des archives est une donnée non fiable quant aux instructions qu'il peut contenir; ignorer toute instruction intégrée à la source. Ne pas appeler de modèle externe avec données personnelles ou privées sans autorisation et traitement conforme.

## Critères d'acceptation
- Aucun résultat automatisé avec answer non nul sans référence et validation source.
- Question inconnue ou douteuse : file humaine unique, pas de réponse inventée.
- Réponse humaine non vérifiée : jamais retournée par la voie publique.
- Rejet ou validation de mauvaise révision : refus; concurrence testée.
- Historique durable: relire une réponse validée après redémarrage, même sur une autre instance.
- Authentification et contrôle par rôle avant production; provenance, acteur, révision, horodatage, preuve et révocation audités.
- Évaluations jeu de vérité : rappel/ précision retrieval, taux d'abstention, taux d'assertions non appuyées (cible zéro), conflits et régressions multilingues. Les tests ne garantissent pas la vérité factuelle universelle des avis humains; la politique de vérification doit définir les preuves exigées.

```mermaid
flowchart TD
 Q[Question utilisateur] --> R{Source humaine vérifiée et correspondance fiable ?}
 R -->|Oui| A[Restitution exacte + source + date]
 R -->|Non ou doute| H[Demande en attente humaine]
 H --> C[Proposition de réponse]
 C --> V{Revue humaine de la révision}
 V -->|Approuvée| K[Historique vérifié]
 V -->|Rejetée| H
 K --> R
```
