# Système expert d'avis — dossier d'architecture de référence
Version 0.1, 18/12/2026, statut proposé / démonstration vérifiée. Le français est la langue de référence. Organisation inspirée d'ISO/IEC/IEEE 42010 : parties prenantes, préoccupations, points de vue, décisions et traçabilité; ne constitue pas une attestation normative.

## 1. Vision, périmètre et parties prenantes
Système de collecte de questions et de réponses/avis. Le caractère expert (règles d'inférence, expertise humaine, ou hybride), le nombre d'avis, la validation officielle, les acteurs et données historiques sont à confirmer. Utilisateur final : simplicité et accessibilité; expert : intégrité des avis; administrateur : identité, audit et opérations; exploitation : résilience, scaling, déploiement réversible; sécurité : confidentialité, intégrité, disponibilité; mainteneur : séparation des responsabilités, tests, versions; traducteur : catalogue et validation.

## 2. Vue de contexte et composants
```mermaid
flowchart LR
 U[Utilisateur navigateur] --> Q
 subgraph S[Système expert d'avis]
 Q[QuestionnaireExpert / interface] --> K[APIWebServiceSystemExpertCSharp / SDK HTTP]
 K -->|Contrat v1| W[ProjetWCF / API ASP.NET Core]
 W --> D[APIQuestionnaireWebExpert / domaine et ports]
 W --> P[(Stockage durable à réaliser)]
 end
 I[Service identité OIDC prévu] -. authentification et autorisation .-> Q
 I -. jetons .-> W
 W -. traces et métriques .-> O[Collecteur observabilité prévu]
 P -. sauvegarde chiffrée .-> B[Stockage de sauvegarde prévu]
```
Le prototype repose sur un stockage local mémoire isolé, sans authentification. Les services externes sont des cibles, non des intégrations exécutées. Le domaine ne dépend pas des transporteurs ou infrastructures. La façade HTTP est hébergée dans le moteur, le SDK n'ajoute pas de saut réseau. Les données serveur ne sont jamais partagées directement avec l'interface.

## 3. Vue logique - UML classes
```mermaid
classDiagram
 class Question {
   +Guid Id
   +string Text
   +string Answer
   +Create(text)
   +WithAnswer(answer)
 }
 class IQuestionRepository {
   <<interface>>
   +TryAdd(question)
   +Find(id)
   +List(offset,limit)
   +TryAnswer(id,answer)
 }
 class InMemoryQuestionRepository
 class ExpertClient
 class QuestionDto
 IQuestionRepository ..> Question
 InMemoryQuestionRepository ..|> IQuestionRepository
 ExpertClient ..> QuestionDto
```
Invariants de démonstration: clé NFC et casse invariante; identifiant opaque; une transition de réponse atomique; longueur bornée; modèle immuable. L'ancien identifiant texte/entier nécessite une table de correspondance. Pour multi-avis, introduire agrégat et cardinalités validés, concurrence optimiste et événements de domaine; pas de modification silencieuse à ce stade.

## 4. Vue dynamique - parcours nominal et alternatives
```mermaid
sequenceDiagram
actor U as Utilisateur
participant Q as Questionnaire
participant S as SDK HTTP
participant W as API
participant D as Domaine et repository
U->>Q: Poser une question
Q->>S: CreateAsync
S->>W: POST /api/v1/questions
W->>D: Valider et insérer
alt nouvelle question
 D-->>W: enregistrée
 W-->>S: 201 + DTO
 S-->>Q: DTO
 Q-->>U: affichage
else doublon ou données invalides
 W-->>S: 409 ou 400
 S-->>Q: erreur
 Q-->>U: message localisé
end
```
```mermaid
stateDiagram-v2
 [*] --> NonRepondue: création
 NonRepondue --> Repondue: réponse valide
 Repondue --> Repondue: nouvelle réponse refusée (prototype)
```

## 5. Vue déploiement et exploitation
```mermaid
flowchart TD
 B[Navigateurs desktop et mobiles] --> L[HTTPS / équilibrage à réaliser]
 L --> Q1[Interface replica 1]
 L --> Q2[Interface replica N]
 Q1 --> G[Service API interne]
 Q2 --> G
 G --> A1[API replica 1]
 G --> A2[API replica N]
 A1 --> DB[(Base partagée transactions)]
 A2 --> DB
 DB --> BK[Sauvegarde testée]
 A1 --> T[Traces et métriques]
 A2 --> T
```
Cible Linux OCI x64/arm64; environnements séparés, secrets injectés, TLS, probes readiness/liveness, application sans état, DB transactions et migrations expand/contract, limitation de débit distribuée, health checks et rollback. Scale-up: mesurer saturation CPU/mémoire/IO, index, pools, quotas; scale-out: benchmark 1 et N réplicas, conflits et pas de perte de données. Fixer SLO p95, débit, disponibilité, RTO/RPO en co-conception, pas de valeur inventée. Prototype : HTTP loopback ports 5080/5081, mode Development uniquement. Pas de données personnelles.

## 6. Contrat et intégration
DTO CreateQuestion, AddAnswer, QuestionDto. Routes v1 POST/GET collection, GET item, POST answer; 201, 200, 204, 400, 404, 409. Contrat à compléter OpenAPI, pagination et sécurité. Versionner le manifeste des quatre SHA; le test e2e checkout des révisions et couvre création, lecture, réponse, conflit. Les anciennes branches sont intactes. Compatibilité SOAP/ASMX, XML/HTML/CSV et suppression/mise à jour à tester avant retrait du legacy. Aucun moteur d'inférence confirmé.

## 7. Sécurité, risques, qualité et maintenance
Voir [contrôles et preuves](securite.md). STRIDE : spoofing identité, falsification d'avis, répudiation, divulgation, saturation, élévation de privilèges. À implémenter : OIDC, contrôles de propriété, validation métier, audit minimal, quotas, stockage protégé, SBOM, signatures, tests DAST et dépendances, sauvegardes. Gate release: zéro échec de tests ou contrôles critiques non acceptés, preuve de restauration et revue humaine. Mesurer couverture des règles métier, tests unitaires/intégration/contrats/E2E, performance et accessibilité. Toute anomalie suit PDCA avec test rouge reproduit, correctif vert, prévention documentée.

## 8. Multilingue et distribution
Français de référence; catalogue de textes initial FR/EN/ES/PT/DE/IT/AR/ZH/HI/JA/RU, RTL arabe. Internationaliser erreurs stables et traductions UI, dates/nombres, pluriels, encodage, recherche Unicode et accessibilité. Les guides FR et supports EN initiaux sont dans chaque dépôt; traduction professionnelle et test d'exhaustivité avant publication. Web responsive d'abord; PWA et applications natives si nécessaires, profils/signatures/licences par store, Linux distribution adaptée. Six RIDs de démonstration sont ciblés par la CI, sans promesse de compatibilité tous stores. Les libs n'ont pas d'installeur séparé.

## 9. ADR / décisions
| ADR | Décision et état |
|---|---|
| ADR-001 | .NET 11 STS stable et correctifs mensuels; accepté pour la démo, réévaluer support/LTS si requis. |
| ADR-002 | Quatre dépôts fonctionnels indépendants; dépendances par SHA en intégration, futur packages versionnés. |
| ADR-003 | Domaine pur et port atomique; stockage mémoire local uniquement, interdit en production. |
| ADR-004 | Question à une réponse pour l'incrément; cardinalité et workflow d'avis à confirmer. |
| ADR-005 | UI web responsive; PWA/natif/stores conditionnés aux preuves. |
| ADR-006 | PostgreSQL ou MySQL, migrations, fournisseur identité, hébergement, règles de résidence/traitement, SLO à confirmer. |
| ADR-007 | Futur dépôt central `systeme-expert-avis`: manifeste de versions, runbooks, infrastructure, CI/CD intégrée, aucun code source dupliqué. Création après validation des composants. |

## 10. Traçabilité de l'incrément
| Exigence | Preuve |
|---|---|
| Question normalisée et réponse immuable | APIQuestionnaireWebExpert: tests domaine |
| API v1 et sérialisation | APIWebServiceSystemExpertCSharp: tests SDK |
| Doublons/concurrence et statuts | ProjetWCF: tests repository et smoke HTTP |
| Assemblage des quatre sources | QuestionnaireExpert: E2E local et manifeste de SHA |
| Cross-platform | GitHub Actions build/test Windows, Linux, macOS |
| Installateur | tests ZIP, digest, traversal, collision, symlink, RID, non-écrasement |
| Production/stores | non acquis: sécurité, stockage durable, tests native, publication, support |
Voir [feuille de route globale](../../tasks/roadmap-global.md) et les pull requests des quatre dépôts.

## Actualisation métier : historique humain vérifié
Les états de référence sont PendingHuman, PendingVerification, Verified. L'assistant restitue le texte exact d'une source vérifiée ou oriente vers la file humaine; il ne répond pas librement. Le chemin de vérification est séparé du chemin de consultation et protégé contre les anciennes révisions. Un adaptateur PostgreSQL configurable est proposé pour la persistance partagée en démonstration; la migration legacy et l'authentification de production restent à valider. La chronologie du projet, confirmée par le propriétaire, est trois dépôts originaux plus un dépôt du démarrage de modernisation. Voir [ADR-008](adr-008-historique-verifie.md).
