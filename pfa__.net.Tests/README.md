Partie testing dans le projet smart home ( Application web de gestion intelligente des équipements domestiques, basée sur une architecture microservices)

Tests

Les tests du service .NET sont écrits avec xUnit, Moq et SQLite.

Résultat : 41 tests, 0 échec.


Type	| Ce qui est testé |	Outils
Unitaires|	Contrôleurs, service et repository	| xUnit, Moq, SQLite
Intégration |	Endpoints de l'API REST, avec authentification	| xUnit, SQLite


pour lancer le test : dotnet test ( tous le tests)
Lancer seulement une catégorie : 
dotnet test --filter "FullyQualifiedName~Unit"
dotnet test --filter "FullyQualifiedName~Integration"


Couverture de code:dotnet test --collect:"XPlat Code Coverage"

Auteure

El Goual Zhour – élève ingénieure en Génie Informatique, EHEI Oujda LinkedIn · GitHub