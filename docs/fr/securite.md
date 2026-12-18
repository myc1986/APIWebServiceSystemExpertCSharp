# Sécurité — preuves et travaux restant à faire
Ce dépôt contient un incrément moderne non homologué. Les sources historiques ne sont pas incluses dans le périmètre de l'analyse CodeQL moderne; leur audit et la validation de la migration restent obligatoires.
| Contrôle | Statut / preuve attendue |
|---|---|
| Développement sécurisé (NIST SSDF, ISO/IEC 27001/27002) | Permissions minimales lecture en CI; CodeQL avec permission d'écriture limitée aux résultats de sécurité; revue et protection de branche à activer. |
| OWASP ASVS/API Security; MASVS si client natif | Validation des entrées et tests initiaux; modèle de menace et traçabilité exigence-test à compléter. Aucune certification. |
| Chaîne d'approvisionnement | SHA des actions critiques; Dependabot déclaré; à ajouter: scan des secrets et dépendances, SBOM, signatures et provenance des releases. |
| Authentification et autorisation | Non implémentées; prototype local uniquement. Avant production, OIDC, scopes et propriété des ressources; 401/403 et isolation testés. |
| Données et vie privée | Données synthétiques uniquement, aucune migration réelle; classification et RGPD selon traitements, sauvegardes, rétention, chiffrement et contrôle d'accès à valider. |
| Disponibilité | Mesurer p95/CPU/RAM/débit; base partagée, tests 1→N réplicas, failover, restauration RPO/RTO et rollback. |
| Accessibilité | WCAG 2.2 AA comme objectif; tests clavier/lecteur d'écran puis audit. |
Procédure PDCA par finding: reproduire en environnement isolé sans données personnelles, évaluer, test de régression, correctif relu, preuve CI, vérifier risque résiduel. Ne pas publier de détails exploitables ou secrets dans les issues publiques. Conditions de publication: revue humaine, contrôle des alertes, scan DAST staging, signature, approbation et restauration vérifiée.
Références: https://asvs.owasp.org/ ; https://mas.owasp.org/MASVS/ ; https://csrc.nist.gov/pubs/sp/800/218/final ; https://www.iso.org/standard/27001.
