# ADR-009 — LLM adapté au moindre coût et secours humain
Statut: exigence métier confirmée. Par défaut aucune dépense autorisée. Un LLM qualifié ne peut sélectionner que la référence d'une réponse humaine vérifiée. Le serveur lit le texte exact de cette référence après contrôle; le modèle ne rédige jamais le contenu retourné.

1. Rechercher une source vérifiée (actuellement clé exacte; retrieval sémantique conservateur à qualifier).
2. Si aucune correspondance, ajouter/réutiliser la question dans la file humaine sans appel IA.
3. Filtrer catalogue: qualification pour sélection de sources, langues, capacité, tarif valide, autorisation locale/externe; classer par plafond de coût en EUR. À égalité préférer le local.
4. Réserver atomiquement avant appel le coût maximal de la requête sur le mois UTC. Aucun budget positif par défaut. Les tarifs doivent être configurés/vérifiés par l'administrateur, avec expiration, sans inventer des prix; utilisation de données externes désactivée par défaut.
5. Le modèle reçoit le minimum nécessaire et ne retourne qu'un identifiant de source ou null. Contrôler identité, état et révision; si aucune source confirmée, ne jamais générer de réponse.
6. Si le budget est insuffisant, le fournisseur refuse le quota, aucun modèle éligible ou résultat ambigu, créer une demande humaine durable même si la source existe. Un expert peut choisir de réutiliser la source vérifiée; le demandeur consulte le résultat par identifiant de demande.
7. Réservation conservative non remboursée automatiquement en cas d'erreur ou comptage incertain. Le plafond de l'application n'est pas le solde réel d'un fournisseur et ne garantit pas sa facture; configurer également les plafonds chez les fournisseurs et contrôler les factures. Les coûts locaux réels (électricité/hébergement) peuvent être configurés, zéro crédit externe n'est pas zéro coût d'exploitation.

Sécurité: ne pas exposer une clé API, ne jamais activer une API externe sans politique données/contrat, contrôler les rôles humains avant production, privilégier la minimisation, les paramètres réseau approuvés et l'absence de redirection. Aucun appel réel ni dépense dans les tests; modèle simulé. La sélection sémantique de paraphrases et la qualification des modèles réels restent des jalons de production.
