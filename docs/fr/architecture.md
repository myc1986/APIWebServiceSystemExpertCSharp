# Architecture SDK / contrat HTTP v1
```mermaid
sequenceDiagram
participant U as QuestionnaireExpert
participant C as ExpertClient
participant A as Service ASP.NET Core
U->>C: CreateAsync(text)
C->>A: POST /api/v1/questions
A-->>C: 201 QuestionDto
C-->>U: QuestionDto
```
DTO indépendants du domaine, protocole HTTPS hors développement local. Pas de stockage dans ce dépôt. Autorisation et codes d'erreur à valider avant production.
