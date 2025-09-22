# WebGenericRepository

Ce projet est une implémentation d’un pattern Repository générique en C# avec .NET 8. Il vise à fournir une structure réutilisable pour la gestion des entités dans une application ASP.NET Core, facilitant ainsi l’accès et la manipulation des données.

## Fonctionnalités principales

- **Repository générique (`IBaseRepository<T>`)** : Interface définissant les opérations CRUD de base pour toute entité héritant de `BaseClass`.
- **Repositories spécifiques** : Implémentations pour des entités comme `Category` et `Product`.
- **Contrôleurs API** : Exposition des opérations CRUD via des contrôleurs RESTful (`CategoriesController`, `ProductsController`).
- **Asynchrone** : Toutes les opérations sont asynchrones pour de meilleures performances.

## Structure du projet

- `Repositories/Interfaces/` : Interfaces des repositories (`IBaseRepository`, `ICategoryRepository`, `IProductRepository`).
- `Repositories/` : Implémentations concrètes des repositories.
- `Controllers/` : Contrôleurs API pour les entités.
- `Models/` : Modèles de données (ex : `BaseClass`, `Category`, `Product`).

## Exemple d’utilisation

Pour ajouter une nouvelle entité :
1. Créez un modèle héritant de `BaseClass`.
2. Créez une interface de repository spécifique si besoin.
3. Implémentez le repository.
4. Ajoutez un contrôleur pour exposer l’API.

## Prérequis

- .NET 8 SDK
- Visual Studio 2022 ou ultérieur

## Lancer le projet

## Auteur

[marckodjo](https://github.com/marckodjo/WebGenericRepository)