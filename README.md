# Merjane - Refactoring

Séparation des responsabilités entre la couche HTTP, l’orchestration des commandes et les règles métier.

Les règles des trois types de produits sont testables indépendamment de la base de données. Un test d’intégration couvre les stocks, les notifications et la réponse HTTP.

### Consignes .NET: 
* Ignorez les migrations BDD
* Ne pas modifier les classes qui ont un commentaire: `// WARN: Should not be changed during the exercise
`
* Pour lancer les tests: `dotnet test`
