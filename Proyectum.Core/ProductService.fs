namespace Proyectum.Core

open MongoDB.Driver
open System.Threading.Tasks
open System

type ProductService(connectionString: string, databaseName: string) =
    let client = new MongoClient(connectionString)
    let database = client.GetDatabase(databaseName)
    let collection = database.GetCollection<Product>("products")

    member this.GetAllProductsAsync() : Task<Result<Product list, string>> =
        task {
            try
                let! cursor = collection.FindAsync(fun _ -> true)
                let! products = cursor.ToListAsync()
                return Ok (products |> List.ofSeq)
            with
            | :? MongoException as ex -> return Error $"Database error: {ex.Message}"
            | ex -> return Error $"Unexpected error: {ex.Message}"
        }

    member this.GetProductsByPriceAsync(minPrice: decimal) : Task<Result<Product list, string>> =
        task {
            try
                let filter = Builders<Product>.Filter.Gt((fun p -> p.Price), minPrice)
                let! cursor = collection.FindAsync(filter)
                let! products = cursor.ToListAsync()
                return Ok (products |> List.ofSeq)
            with
            | :? MongoException as ex -> return Error $"Database error: {ex.Message}"
            | ex -> return Error $"Unexpected error: {ex.Message}"
        }

    member this.AddProductAsync(product: Product) : Task<Result<Product, string>> =
        task {
            try
                let validationResult = ProductValidation.validateProduct(product)
                match validationResult with
                | Ok validProduct ->
                    do! collection.InsertOneAsync(validProduct)
                    return Ok validProduct
                | Error errors ->
                    return Error (String.Join(", ", errors))
            with
            | :? MongoWriteException as ex when ex.WriteError.Category = ServerErrorCategory.DuplicateKey ->
                return Error "A product with this ID already exists"
            | :? MongoException as ex -> return Error $"Database error: {ex.Message}"
            | ex -> return Error $"Unexpected error: {ex.Message}"
        }
