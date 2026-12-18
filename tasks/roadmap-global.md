# Expert — Feuille de route globale d’assemblage
**État : proposition auditée statiquement — à valider avant migration.** Quatre dépôts maintenus, branches historiques intactes; aucune application déployée ni résultat de test runtime attesté à ce stade.

## Inventaire & dépendances
| Dépôt | Branche | État observé | Rôle cible proposé |
|---|---|---|---|
| APIQuestionnaireWebExpert | master | Bibliothèques historiques dupliquées et gestionnaire Q/R statique; source retrouvée | Domaine pur et ports de stockage |
| QuestionnaireExpert | Prod | WCF/ASMX .NET Framework 4.5.1; dépendance retrouvée dans APIQuestionnaireWebExpert, intégration à refaire; état en mémoire | Client questionnaire multiplateforme et adaptateur des anciens parcours |
| APIWebServiceSystemExpertCSharp | Prod | .NET Framework 4.5 et Silverlight 5, classes vides | SDK/contrats .NET et façade API versionnée |
| ProjetWCF_SystemExpertWebService | master | ASP.NET HTTP handler, EF5 / modèle MySQL, CRUD Question/Reponse et plusieurs formats | Moteur métier, cas d'usage et stockage durable |
La répartition cible est une hypothèse basée sur les sources, à valider (le moteur d'inférence expert proprement dit n'est pas démontré). La bibliothèque externe a été identifiée dans APIQuestionnaireWebExpert; vérifier les divergences de namespace et contrats.

## Architecture cible
```mermaid
flowchart TD
    U[Web PWA / clients mobile desktop] --> Q[QuestionnaireExpert]
    Q --> A[APIWebServiceSystemExpertCSharp SDK / façade]
    A -->|Contrat HTTPS versionné| W[ProjetWCF moteur / application]
    W --> M[APIQuestionnaireWebExpert / domaine]
    W --> D[(Base relationnelle)]
    A -. identité / droits .-> I[OIDC à valider]
    W -. traces métriques .-> O[Observabilité]
```
Le domaine ne dépend ni du transport ni du stockage; pas de partage direct de tables entre dépôts. Privilégier un service métier modulaire déployable séparément, pas de microservices artificiels. Décider si la façade héberge le transport ou est un SDK direct; éviter deux passes réseau sans valeur. Préserver SOAP/ASMX et les formats historiques seulement si les clients existants en ont besoin; adapter au bord, jamais dans le domaine. Versionner contrat OpenAPI et SDK; tests de compatibilité producteur/consommateur, migrations expand/contract. Identifiant historique texte vs entier : table de correspondance et stratégie de non-perte à valider.

## Séquence intégrée & critères
| Jalon | Dépendances | Critères vérifiables |
|---|---|---|
| G0 audit + co-conception | aucune | builds historiques tentés; compatibilité source retrouvée vérifiée; règles de réponses (1:N ou 1:1), identité, données, langues, accessibilité et objectifs SLO convenus; ADR et modèle de menace approuvés |
| G1 socle .NET 11 | G0 | 4 solutions SDK-style; compilation Linux/Windows/macOS; CI bloquante et tests de caractérisation; aucun SDK preview |
| G2 contrat v1 | G1 | Schéma versionné création/lecture/modification/suppression des questions et réponses; status 201/204/400/404/409/405/406; erreurs structurées; fixtures et compatibilité contrôlées |
| G3 tranche verticale | G2, WCF persistance, API SDK, questionnaire | poser question, consulter, ajouter réponse, retrouver; état persistant après redémarrage, idempotence/concurrence et accès refusé testés; parcours de bout en bout |
| G4 parité + migration | G3 | CRUD et formats explicitement retenus; migration des données en staging avec comptage, contrôle d'intégrité et retour arrière; tests contractuels multi-versions |
| G5 production | G4 | tests sécurité ASVS/MASVS, montée de charge 1→N réplicas et verticale, restauration sauvegarde, SBOM, signatures, staging isolé, observabilité et runbooks validés |
| G6 distribution | G5 | builds signés et tests par plateforme, soumission store après approbation et conformité par canal; déploiement réversible |
Une release globale épingle les quatre versions / SHA dans un manifeste; la CI d'intégration checkout des références vérifiées, démarre le stockage et les services, exécute les parcours E2E, publie preuves et artefacts. Aucune dépendance sur une branche flottante en production.

## Matrice multiplateforme
- Serveurs : image OCI Linux x64/arm64; Windows et macOS en développement/CI, packages autonomes si besoin. Services côté serveur ne sont pas distribués via stores grand public.
- Client web PWA responsive/installable : Chrome, Edge, Safari, Firefox (capacités à tester), clavier/lecteur d'écran, locales et fuseaux.
- Client mobile/desktop : évaluer .NET MAUI (Android, iOS, Windows et Mac Catalyst) avec partage des cas d'usage / client HTTP; Linux via navigateur PWA ou adaptateur desktop dédié après preuve de faisabilité. Pas de promesse universelle pour consoles/TV/plateformes propriétaires non spécifiées.
- Cibles de publication à valider : Google Play (AAB), App Store iOS/macOS (signatures et profils), Microsoft Store (MSIX), distribution Linux (Flatpak/Snap selon validation), web, stores alternatifs selon pays/conditions. Appareils réels, politiques, accessibilité, informations de confidentialité, signatures, comptes développeur, droits et coûts à vérifier.
- Matrice CI OS et architectures; iOS nécessite environnement Apple, signatures et appareils. Build et distribution sont des validations distinctes. Réf. https://learn.microsoft.com/dotnet/maui/what-is-maui.

## Sécurité / conformité
Objectif de conception, non certification : OWASP ASVS 5.0 niveau 2 (niveau 3 selon criticité), MASVS pour mobile, OWASP API Security Top 10; NIST SSDF SP 800-218; ISO/IEC 27001:2022 gouvernance/risques, ISO/IEC 27002 contrôles; RGPD et exigences locales selon les données et territoires, accessibilité WCAG 2.2 AA à valider. PCI DSS uniquement si paiements concernés. Contrôles mappés aux tests et preuves, responsabilités et exceptions datées. Sources officielles : https://asvs.owasp.org/ ; https://mas.owasp.org/MASVS/ ; https://owasp.org/www-project-api-security/ ; https://csrc.nist.gov/pubs/sp/800/218/final ; https://www.iso.org/standard/27001.
- Menaces : accès illégitime à une question/réponse, duplication/concurrence, injection, divulgation via erreurs, exfiltration de secrets, dépendances compromises, abus de volume.
- Contrôles : identité et droits par ressource (tests 401/403), validation des champs et tailles, encodage, requêtes paramétrées, TLS, non-divulgation des erreurs, sauvegardes chiffrées et restauration, chiffrement selon classification, audit et rétention; limitation de débit partagée à définir. Aucun secret prod en CI. Révoquer tout secret réellement exposé avant nettoyage historique avec accord.
- Outils proposés : xUnit, FluentAssertions ou assertions natives, Testcontainers, Playwright, test de contrat, Coverlet, analyseurs Roslyn, dotnet format, CodeQL, Dependabot, Gitleaks, Trivy, CycloneDX SBOM, OWASP ZAP staging, k6, OpenTelemetry. Versions épinglées après examen licences, sécurité, compatibilité .NET11.
- Preuve : tableau contrôle/exigence → cas de test, rapport CI, statut, responsable, risque résiduel, décision d'acceptation. Audit externe et validation juridique distincts.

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

## Décisions ouvertes
- Acteurs/rôles, expert humain ou règles d'inférence, données réelles et compatibilité de la source QuestionnaireWebExpert, nombre de réponses par question, clients SOAP actifs, politique de conservation et contraintes de résidence.
- Hébergeur, DB cible (migration MySQL vs PostgreSQL), exigences SLO/RTO/RPO, budget, marques et stores réellement ciblés, comptes développeur/signatures. Pas de publication ni achat sans accord.

## Actualisation 18/12/2026
Le quatrième dépôt est confirmé et devient le domaine unique. Le SDK et le moteur se référencent par SHA exact dans les CI. Le dépôt central n'est créé que lorsque les composants sont validés; préserver les sources historiques et éviter de recopier le code. Premier incrément : créer, consulter, lister et répondre dans un environnement local de démonstration; aucune parité ni durabilité de production attestée.

## Incrément livré — 18/12/2026
- [x] Quatrième dépôt identifié et intégré; domaine pur .NET 11.
- [x] SDK HTTP, service local, questionnaire web multilingue et test E2E épinglé.
- [x] GitHub Actions vert sur Windows, Linux et macOS pour la première tranche.
- [x] Documentation initiale FR/EN, diagrammes, contrôles et plan de distribution; installer portable et tests.
- [ ] Vérifier packaging, exécution native et résultats CodeQL; compléter SCA, SBOM, secrets, couverture structurée, DAST, règles de protection.
- [ ] Valider co-conception : multi-avis, règles, workflow et modèle données; implémenter persistance durable, autorisation et migration, parité legacy.
- [ ] Mesurer scalabilité, disponibilité, performance et restauration; release staging signée et vérifiée.
- [ ] Traductions complètes, accessibilité, PWA/native et publication store validées, aucun déploiement avant autorisation.
- [ ] Créer le dépôt maître `systeme-expert-avis` dès validation des composants; manifeste d'intégration déjà dans QuestionnaireExpert, aucun doublon de sources.

[Dossier d'architecture transversal](../docs/fr/dossier-architecture.md).

## Décision de co-conception : réponse fondée exclusivement sur l'historique humain vérifié
Une question connue avec réponse humaine vérifiée reçoit le texte de la source, id et date de vérification. Pas de génération libre. Une question inconnue ou sans réponse vérifiée est mise en attente humaine; une proposition doit être vérifiée explicitement, avec révision anti-concurrence. L'IA sémantique future doit identifier des sources, pas inventer ni compléter leur contenu. Évaluer les paraphrases, ambiguïtés et conflits par des jeux de vérité; abstention si doute. Migrer les réponses historiques avec provenance, autorisation et statut de vérification; ne jamais supposer que les données legacy sont validées. La démo ne prouve ni séparation des identités ni persistance durable.

## Précision de l'historique du projet
Le propriétaire précise que la demande d'origine portait sur trois dépôts; le quatrième dépôt du périmètre actuel correspond au début de la modernisation interrompue, pas à une quatrième application d'origine. Le domaine est maintenu comme couche commune pour éviter toute duplication.

## Priorités suivantes (ADR-008)
- [x] Question inconnue: file humaine; question connue: réponse exacte vérifiée, ID et date.
- [x] Proposition humaine distincte et validation/rejet explicites; API, SDK, questionnaire et tests inter-dépôts.
- [ ] Qualifier l'option PostgreSQL et l'activation par configuration; migrer l'historique avec preuve de validation, ne rien déclarer vérifié par défaut.
- [ ] Authentification, rôles, audit, révocation, confidentialité et séparation effective des acteurs.
- [ ] Recherche sémantique IA: sources autorisées et vérifiées, évaluations, seuils et abstention; jamais de génération libre.
[Détails ADR-008](../docs/fr/adr-008-historique-verifie.md).

## ADR-009 — nouveau besoin confirmé
Le routeur de LLM doit qualifier les modèles par activité et langues, trier les coûts maximaux et respecter le plafond mensuel. Aucun budget payant autorisé par défaut. Les modèles externes ne sont autorisés qu'après décision explicite et configuration; les tests restent sans appels réels. Quand le modèle est indisponible, les crédits épuisés, une source absente ou ambiguë, la demande bascule vers un humain; préserver la source existante et enregistrer une tâche distincte si elle était déjà vérifiée. [ADR détaillé](../docs/fr/adr-009-routeur-ia-budget.md).
