CREATE TABLE categories(
    categoryid INT PRIMARY KEY AUTO_INCREMENT,
    categoryname VARCHAR(100) UNIQUE
);

CREATE TABLE products(
    productid INT PRIMARY KEY AUTO_INCREMENT,
    productcode VARCHAR(20) UNIQUE NOT NULL,
    productname VARCHAR(150) NOT NULL,
    categoryid INT, CONSTRAINT fkp FOREIGN KEY(categoryid) REFERENCES categories(categoryid),
    unit VARCHAR(20) NOT NULL,
    listprice DECIMAL(12, 2) CHECK(listprice >= 0)
);

CREATE TABLE customers(
    customerid INT PRIMARY KEY AUTO_INCREMENT,
    email VARCHAR(150) NOT NULL UNIQUE,
    customername VARCHAR(150) NOT NULL,
    city VARCHAR(100) NOT NULL
);

CREATE TABLE orders(
    orderid INT PRIMARY KEY AUTO_INCREMENT,
    ordernumber VARCHAR(20) UNIQUE NOT NULL,
    orderdate DATE NOT NULL,
    customerid INT NOT NULL, CONSTRAINT fkc FOREIGN KEY(customerid)  REFERENCES customers(customerid),
    status ENUM('New', 'Processing', 'Shipped', 'Completed', 'Cancelled') NOT NULL DEFAULT 'New'
);

CREATE TABLE orderitems(
    orderid INT, CONSTRAINT o_id FOREIGN KEY(orderid)  REFERENCES orders(orderid),
    productid INT, CONSTRAINT pid FOREIGN KEY(productid) REFERENCES products(productid),
    quantity INT CHECK(quantity > 0),
    unitprice DECIMAL
);