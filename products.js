use proyectum;

db.createCollection("products", {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["name", "price", "stock"],
      properties: {
        name: {
          bsonType: "string",
          minLength: 1,
          description: "Product name is required and must be a non-empty string"
        },
        price: {
          bsonType: "decimal",
          minimum: 0.01,
          description: "Price must be a positive decimal number"
        },
        stock: {
          bsonType: "int",
          minimum: 0,
          description: "Stock must be a non-negative integer"
        }
      }
    }
  }
});

db.products.createIndex({ "name": 1 });
db.products.createIndex({ "price": 1 });
db.products.createIndex({ "stock": 1 });

db.products.insertMany([
  {
    _id: ObjectId(),
    name: "Laptop",
    price: NumberDecimal("999.99"),
    stock: 10
  },
  {
    _id: ObjectId(),
    name: "Mouse",
    price: NumberDecimal("29.99"),
    stock: 50
  },
  {
    _id: ObjectId(),
    name: "Keyboard",
    price: NumberDecimal("79.99"),
    stock: 25
  },
  {
    _id: ObjectId(),
    name: "Monitor",
    price: NumberDecimal("299.99"),
    stock: 15
  }
]);

db.products.find().pretty();
