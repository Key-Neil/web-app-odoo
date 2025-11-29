# Application Web de Gestion de Commandes Odoo

## Description

Cette application ASP.NET Core permet de se connecter à une instance Odoo, d'afficher une liste de produits et de créer des commandes de vente (sale.order) en utilisant l'API JSON-RPC d'Odoo.

## Fonctionnalités

### 1. Connexion à Odoo
- Authentification via l'endpoint `/web/session/authenticate`
- Gestion des sessions avec cookies
- Récupération automatique de la liste des produits après connexion

### 2. Affichage des Produits
- Liste complète des produits disponibles
- Affichage des détails : ID, Nom, Référence, Prix, Quantité disponible, Catégorie, Max Invités
- Utilisation de l'endpoint `/web/dataset/call_kw` en mode `search_read`

### 3. Création de Commandes
- Sélection d'un produit depuis la liste
- Définition de la quantité souhaitée
- Spécification du client (Partner ID)
- Création automatique de :
  - La commande (sale.order) via l'endpoint `/web/dataset/call_kw` en mode `create`
  - La ligne de commande (sale.order.line) avec le produit sélectionné
- Affichage d'une page de confirmation avec les détails de la commande créée

## Structure du Projet

```
WebApp/
├── Controllers/
│   └── HomeController.cs          # Contrôleur principal avec logique Odoo
├── Models/
│   ├── ErrorViewModel.cs          # Modèle pour les erreurs
│   ├── Product.cs                 # Modèle pour les produits
│   ├── Order.cs                   # Modèle pour les commandes
│   └── CreateOrderRequest.cs      # Modèle pour les requêtes de création
├── Views/
│   └── Home/
│       ├── Index.cshtml           # Page principale (connexion + liste produits + formulaire)
│       └── OrderConfirmation.cshtml # Page de confirmation de commande
└── Program.cs                     # Configuration de l'application
```

## Méthodes Principales

### HomeController

#### `AuthenticateOdoo()`
```csharp
private async Task<(bool success, string? sessionId, string? userId, HttpClientHandler? handler, string? errorMessage)> 
    AuthenticateOdoo(string baseUrl, string databaseName, string username, string password)
```
- Se connecte à Odoo via JSON-RPC
- Récupère le session_id et l'user_id
- Retourne un HttpClientHandler avec les cookies de session

#### `GetProducts()`
```csharp
private async Task<(bool success, List<Dictionary<string, object>>? products, string? errorMessage)> 
    GetProducts(string baseUrl, string databaseName, string sessionId, HttpClientHandler handler)
```
- Récupère la liste des produits via `search_read`
- Modèle Odoo utilisé : `product.product`
- Champs récupérés : id, name, default_code, list_price, qty_available, categ_id, max_guests

#### `CreateOrderInOdoo()`
```csharp
private async Task<(bool success, int? orderId, string? errorMessage)> 
    CreateOrderInOdoo(string baseUrl, string databaseName, HttpClientHandler handler, 
                      int productId, double quantity, int partnerId)
```
- **Étape 1** : Crée une commande (sale.order) via `create`
  - Paramètres : partner_id, date_order
- **Étape 2** : Crée une ligne de commande (sale.order.line) via `create`
  - Paramètres : order_id, product_id, product_uom_qty
- Retourne l'ID de la commande créée

#### `GetOrder()`
```csharp
private async Task<(bool success, Dictionary<string, object>? order, string? errorMessage)> 
    GetOrder(string baseUrl, string databaseName, HttpClientHandler handler, int orderId)
```
- Récupère les détails d'une commande via `search_read`
- Champs récupérés : id, name, partner_id, date_order, amount_total, state

## Utilisation

### 1. Prérequis
- .NET 9.0 SDK
- Instance Odoo accessible (localhost:8069 par défaut)
- Base de données Odoo configurée
- Utilisateur Odoo avec les droits nécessaires

### 2. Configuration
Les paramètres par défaut dans l'interface :
- **URL** : `http://localhost:8069/`
- **Database** : `odoo-db`
- **Username** : `test@test.com`
- **Password** : `Test1234*`

Modifiez ces valeurs selon votre configuration.

### 3. Exécution

```powershell
cd WebApp
dotnet restore
dotnet run
```

L'application sera accessible sur : `https://localhost:5001` ou `http://localhost:5000`

### 4. Workflow

1. **Page d'accueil** : Saisir les informations de connexion Odoo
2. **Clic sur "Load products"** : Authentification et affichage des produits
3. **Formulaire de commande** :
   - Sélectionner un produit dans la liste déroulante
   - Définir la quantité
   - Spécifier l'ID du client (Partner ID)
4. **Clic sur "Créer Commande"** : Création de la commande dans Odoo
5. **Page de confirmation** : Affichage des détails de la commande créée

## API Odoo Utilisée

### Endpoints

1. **Authentification**
   ```
   POST /web/session/authenticate
   ```

2. **Opérations CRUD**
   ```
   POST /web/dataset/call_kw
   ```

### Exemples de Requêtes

#### Search_Read (Récupération de produits)
```json
{
  "jsonrpc": "2.0",
  "method": "call",
  "params": {
    "model": "product.product",
    "method": "search_read",
    "args": [],
    "kwargs": {
      "fields": ["id", "name", "list_price"],
      "limit": 50
    }
  }
}
```

#### Create (Création de commande)
```json
{
  "jsonrpc": "2.0",
  "method": "call",
  "params": {
    "model": "sale.order",
    "method": "create",
    "args": [{
      "partner_id": 1,
      "date_order": "2025-11-29 10:00:00"
    }],
    "kwargs": {}
  }
}
```

## Notes Importantes

### Gestion des Sessions
- Le `session_id` est stocké dans un cookie
- Le cookie est réutilisé pour toutes les requêtes suivantes
- Le `HttpClientHandler` conserve les cookies automatiquement

### Modèles Odoo
- **product.product** : Produits
- **sale.order** : Commandes de vente
- **sale.order.line** : Lignes de commande

### ID du Client (Partner)
Par défaut, l'application utilise `partner_id = 1`. Assurez-vous que cet ID existe dans votre base Odoo ou modifiez-le selon vos besoins.

Pour trouver des IDs clients valides, vous pouvez :
1. Vous connecter à Odoo
2. Aller dans Ventes → Clients
3. Consulter l'URL d'un client : `...res.partner/XXX` (XXX est l'ID)

## Dépannage

### Erreur "Authentication failed"
- Vérifiez l'URL Odoo
- Vérifiez le nom de la base de données
- Vérifiez les identifiants utilisateur

### Erreur "Failed to create order"
- Vérifiez que le `partner_id` existe
- Vérifiez que l'utilisateur a les droits de créer des commandes
- Consultez les logs Odoo pour plus de détails

### Erreur "Failed to add product line"
- Vérifiez que le `product_id` existe
- Vérifiez que le produit peut être vendu
- Vérifiez la configuration du produit dans Odoo

## Améliorations Possibles

- [ ] Récupérer la liste des clients (partners) depuis Odoo
- [ ] Permettre l'ajout de plusieurs lignes de commande
- [ ] Implémenter la confirmation de commande (bouton "Confirm")
- [ ] Ajouter la gestion des erreurs avec messages détaillés
- [ ] Stocker les informations de session (URL, database, session_id) dans la session ASP.NET
- [ ] Ajouter une page pour visualiser toutes les commandes
- [ ] Implémenter la modification et suppression de commandes

## Auteur

Projet réalisé dans le cadre du laboratoire sur l'intégration avec Odoo.
