
## What is TypeScript?


   TypeScript is JavaScript with one big addition: types. A type tells what kind of value something should be, like a number, a piece of text, or true/false.

   Help you catch mistakes early and make your code easier to understand.

   was made by Microsoft in 2012


```
let username: string = 'John';
let points: number = 32;
let active: boolean = true;

console.log(username, points, active);
```

## Why use TypeScript?

JavaScript is a loosely typed language, and nothing stops you from mixing up values:

```
add(5, "10"); // "510" (text joined, numbers are not added)
```


in TS 
```
add(5, "10"); // Error: "10" is not a number
```


## How do I use TypeScript?

Browsers do not understand TypeScript directly. You need a tool that turns your TypeScript into plain JavaScript.

A common way is to use the official TypeScript compiler, which transpiles TypeScript code into plain JavaScript.

TypeScript is transpiled into JavaScript using a compiler.

TypeScript being converted into JavaScript means it runs anywhere that JavaScript runs!

TypeScript has an official compiler which can be installed using a package manager (npm).


## Versions 
The current stable version of TypeScript is 7.0.2 (with 7.1 in pre-release).
For legacy React projects, the standard stable releases were 3.0 – 3.2 in late 2018  Infosys work and 3.8 – 4.1 in 2020 Globant


## Local setup with NPM
I dont remember exactly some path and npm package we installed and then .ts file worked

## TypeScript Simple Types

**Primitive Types**
Five primitive types i have often used

   **Number**

   Represents both integers and floating-point numbers.

   TypeScript uses the same number type for all numeric values.

```
let decimal: number = 6;
let hex: number = 0xf00d;       // Hexadecimal
let binary: number = 0b1010;     // Binary
let octal: number = 0o744;      // Octal
let float: number = 3.14;      // Floating point
```

**String**
Represents text data.

Can use single quotes ('), double quotes ("), or backticks (`) for template literals.

```
let color: string = "blue";
let fullName: string = 'John Doe';
let age: number = 30;
let sentence: string = `Hello, my name is ${fullName} and I'll be ${age + 1} next year.`;
```

**BigInt (ES2020+)**
Represents whole numbers larger than 253 - 1.

**Symbol**
Creates unique identifiers.

Useful for creating unique property keys and constants.
```
const sym1 = Symbol();
const sym2 = Symbol("user_id");
const sym3 = Symbol("user_id");

// Every symbol is completely unique, even with the same description
console.log(sym2 === sym3); // false
```


## Explicit Types and Inference





