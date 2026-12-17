# Expert — Feuille de route APIWebServiceSystemExpertCSharp
**Base : Prod.** Dépôt essentiellement vide côté classes (Silverlight 5 et projet .NET Framework 4.5), ancien projet de modélisation; aucune API fonctionnelle ni test détecté sur la branche auditée. Rôle cible : contrats, SDK et façade à valider.
## Lots
1. A0 — Co-concevoir acteurs, cas d'usage, erreurs, protocoles conservés, frontière de confiance et topologie. Dépend G0; ADR et contrat attendu approuvés.
2. A1 — Créer projets SDK-style .NET 11 (Contracts, Application si orchestration nécessaire, Api/Client), analyseurs et tests. Archiver la solution Silverlight sans prétendre au portage automatique. Dépend A0; build CI Linux/Windows/macOS.
3. A2 — OpenAPI versionnée Q/R, modèles DTO stricts, validation et compatibilité; client HttpClient avec timeouts et annulation. Dépend A1/W2. Preuve : tests de contrat pour 201/400/404/409, sérialisation, annulation et rupture de compatibilité.
4. A3 — Tranche verticale appels au moteur : create/read question, add/read réponse, update/delete retenus après co-conception. Dépend W2/A2; preuves E2E et 1→N réplicas sans état; pas de stockage partagé direct.
5. A4 — Authn/authz après validation, scopes et propriété des ressources, erreurs structurées, secrets, TLS, limites et télémétrie; tests négatifs et DAST. Dépend A3 et ADR identité.
6. A5 — Distribution SDK versionné, artefacts signés, SBOM et publication staging; workflow multi-dépôts et manifeste global; rollback exercice. Dépend A4/G4. Pas de publication publique avant accord.
## Règles communes (Definition of Done)
- Co-conception : atelier métier et UX, parcours et règles métier documentés, maquettes accessibles testées avec utilisateurs, validation des critères avant développement. ADR versionné pour toute décision structurante.
- Agile : sprints de deux semaines proposés, backlog priorisé P0 (blocage/sécurité), P1 (fonctionnalité), P2 (optimisation), démo et rétro. Aucune durée de livraison garantie avant estimation.
- PDCA par anomalie : Plan (reproduire, impact, hypothèse, test rouge), Do (correctif minimal), Check (tests verts, preuve CI, métriques), Act (refactor, prévention, documentation).
- Clean Architecture : Domain sans dépendance d'infrastructure; Application dépend du domaine; Infrastructure et Présentation implémentent les ports; composition à la racine. SOLID, DRY sans abstraction prématurée. Revue obligatoire.
- .NET 11 stable, SDK 11.0.101, runtime 11.0.1 au 17/12/2026; global.json sans préversion, correctifs mensuels, réévaluation du support. Référence : https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core.
- CI par PR et push : restore verrouillé, format/analyseurs, build warnings-as-errors, tests unitaires/intégration/contrat, couverture (cible initiale 80% lignes métier nouvelles, revue des cas critiques), SAST, SCA, secrets, SBOM, artefacts immuables; pas de fusion si échec. TDD red-green-refactor et preuve du test de régression.
- CD : build reproductible, signature/provenance, staging isolé, smoke tests, validation humaine production, déploiement progressif et rollback vérifié. Aucun déploiement réel ni publication store avant autorisation et comptes/signatures disponibles.
- Sécurité : modèle de menace STRIDE et registre des risques, moindre privilège, authentification/autorisation à définir en co-conception, données minimisées, audit sans données sensibles, TLS, validation/encodage, secrets hors Git, remédiation des dépendances, audit indépendant. Pas de conformité certifiée implicite. Ne pas publier de détails de secrets ou de reproduction d'exploits dans les issues publiques.
- Scalabilité verticale : profilage, CPU/mémoire, index, quotas. Horizontale : processus web sans état, données durables partagées, réplicas + équilibrage, tests de concurrence, limites et timeouts; objectifs p95, débit et disponibilité à fixer avec le métier.
- Chaque lot ci-dessous doit être découpé en PR courtes, vérifié par CI et accepté après démonstration.
## Assemblage
Voir [feuille de route globale](roadmap-global.md) et interfaces coordonnées avec QuestionnaireExpert et ProjetWCF_SystemExpertWebService.
