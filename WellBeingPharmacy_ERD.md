
```mermaid
erDiagram

    AspNetUsers {
        string Id PK
        string UserName
        string Email
        string PasswordHash
    }

    AspNetRoles {
        string Id PK
        string Name
    }

    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }

    Categories {
        int Id PK
        string Name
        string Description
    }

    Products {
        int Id PK
        string Name
        string Description
        decimal Price
        int StockQuantity
        string ImageUrl
        int CategoryId FK
    }

    Orders {
        int Id PK
        string UserId
        string CustomerName
        string PhoneNumber
        string DeliveryAddress
        datetime OrderDate
        decimal TotalAmount
        string PaymentMethod
        string PaymentStatus
        string OrderStatus
    }

    OrderItems {
        int Id PK
        int OrderId FK
        int ProductId
        string ProductName
        decimal Price
        int Quantity
    }

    CustomerProfiles {
        int Id PK
        string UserId UK
        string FullName
        string PhoneNumber
    }

    CustomerAddresses {
        int Id PK
        int CustomerProfileId FK
        string AddressTitle
        string FullAddress
        string City
        string PostalCode
        boolean IsDefault
    }

    Reviews {
        int Id PK
        int ProductId FK
        string UserId
        int Rating
        string Comment
        datetime CreatedAt
        boolean IsApproved
    }

    %% ASP.NET Core Identity relationships

    AspNetUsers ||--o{ AspNetUserRoles : has
    AspNetRoles ||--o{ AspNetUserRoles : assigned

    %% Logical user references (not database foreign keys)

    AspNetUsers ||--o{ Orders : "logical user reference"
    AspNetUsers ||--o| CustomerProfiles : "logical user reference"
    AspNetUsers ||--o{ Reviews : "logical user reference"

    %% Application database relationships

    Categories ||--o{ Products : contains
    Orders ||--|{ OrderItems : contains
    CustomerProfiles ||--o{ CustomerAddresses : has
    Products ||--o{ Reviews : receives
```
