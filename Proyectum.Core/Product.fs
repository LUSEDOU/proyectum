namespace Proyectum.Core

open MongoDB.Bson
open MongoDB.Bson.Serialization.Attributes

[<CLIMutable>]
type Product =
    {
        [<BsonId>]
        [<BsonRepresentation(BsonType.ObjectId)>]
        Id: string
        Name: string
        Price: decimal
        Stock: int
    }

module ProductValidation =
    let validateProduct (product: Product) =
        let errors = ResizeArray<string>()

        if System.String.IsNullOrWhiteSpace(product.Name) then
            errors.Add("Name cannot be empty")

        if product.Price <= 0m then
            errors.Add("Price must be greater than 0")

        if product.Stock < 0 then
            errors.Add("Stock cannot be negative")

        if errors.Count = 0 then
            Ok product
        else
            Error (errors |> List.ofSeq)
