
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



## Javascript problems

JavaScript is dynamically typed, which means variables are not locked into a specific data type

When you reassign a variable in JavaScript, no conversion happens under the hood:
javascript

         let x = 10;       // x holds a Number
         x = "hello";      // x now holds a String (it was NOT converted to a number)
         x = "25";         // x still holds a String ("25"), not the number 25


When JavaScript Does Convert Internally (Type Coercion)
a process called implicit type coercion—when you perform an operation between mismatched types

         Math operators (-, *, /) force strings into numbers because subtraction, multiplication, and division only make sense with numbers:

The + operator is an exception because it is used for both addition and joining text (concatenation). If either side is a string, JavaScript converts the number into a string instead:

         let result = "10" + 2; // "102" (2 is converted to "2" and joined)

Loose equality (==) converts types to see if they match after conversion, whereas strict equality (===) does 

         "5" == 5;  // true (coerced to match)
         "5" === 5; // false (different types)


## Why JavaScript Works This Way

• Designed for simplicity on the web. JavaScript was originally built in 1995 to add quick, lightweight interactivity to web pages without forcing beginners to write strict type declarations.

• Web forms return text. Almost everything pulled from an HTML webpage—like user input from a form field—starts as a string. Automatic coercion allowed early web scripts to do basic math or comparisons on user input without crashing, even if the developer forgot to manually convert the text first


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


TypeScript offers two ways to work with types:

**Explicit Typing**: You explicitly declare the type of a variable
**Type Inference** : TypeScript automatically determines the type based on the assigned value

Use explicit types for:

         Function parameters and return types

         Object literals

         When the initial value might not be the final type

Use type inference for:

         Simple variable declarations with immediate assignment

         When the type is obvious from the context



Example         
         Explicit typing means you tell TypeScript exactly what type a variable should be:

```
function greet(name: string): string 

// String
greeting: string = "Hello, TypeScript!";

// Number
userCount: number = 42;

// Boolean
isLoading: boolean = true;
```


         Type Inference

```
         // TypeScript infers 'string'
let username = "alice";

// TypeScript infers 'number'
let score = 100;

```

## TypeScript Special Types

TypeScript includes several special types that have specific behaviors in the type system.

These types are used in various scenarios to handle cases where the type might not be known in advance or when you need to work with JavaScript primitives in a type-safe way.


**Type: any**

The any type is the most flexible type in TypeScript.

It tells the compiler to skip type checking for a particular variable


**Type: unknown**

The unknown type is a type-safe counterpart of any.

It's the type-safe way to say "this could be anything, so you must perform some type of checking before you use it".

```
function processInput(value: unknown) {
  // ❌ Compile Error: 'value' is of type 'unknown'.
  // console.log(value.toUpperCase()); 

  // ✅ Manual check (Type Narrowing)
  if (typeof value === "string") {
    // Inside this block, TypeScript knows 'value' is safely a string
    console.log(value.toUpperCase()); 
  }
}

```


Common Ways to "Prove" the Type

Besides typeof, the compiler accepts several other manual checks to unlock an unknown variable:
• instanceof: if (err instanceof Error) (great for try/catch blocks)
• Array.isArray(): if (Array.isArray(data))
• Custom Type Guards: Functions returning value is MyType
• Type Assertions (Bypassing the check): value as string (forces the compiler to trust you without a manual if check, though it is less safe).

**Type : Never**

never is a bottom type that represents values that never occur. Because it represents an empty set of values, no value—not even any, null, or undefined—can be assigned to a variable of type never

like Dead End" or "Emergency Stop" 

         A function like fail(msg: string): never that always throws an error never returns a normal value.

**Type: undefined & null**

In TypeScript, both undefined and null have their own types, just like string or number.

By default, these types can be assigned to any other type, but this can be changed with TypeScript's strict null checks.


undefined means a value hasn't been given yet, while null means you intentionally set the value to "nothing."

      let middleName: string | null = null; 
      let age: number | undefined;



## interface and type 

In TypeScript, both interface and type (type aliases) describe shapes and types at compile time with zero runtime cost. The main difference is scope: interface is focused on object shapes and contracts, while type can name any type (unions, primitives, tuples, mapped/conditional types, and objects)


When to Choose Which

• Choose interface when:
	• Defining object models, public API contracts, or class-based designs using extends and implements.
	• You want declaration merging (such as extending global or library types)


```
interface User {
  name: string;
}
interface User {
  age: number;
}
// Resulting User has both `name` and `age`

```

Choose type when:• Defining union types, literal unions, tuples, or aliases for primitives.
• Using advanced type transformations like mapped types, conditional types, or utility types.
• You want a type that cannot be accidentally merged elsewhere in your codebas


## TypeScript Arrays

TypeScript arrays are ordered collections that enforce static type safety on their elements, ensuring every item matches a specified type

         const names: string[] = [];

         names.push("Dylan");

The readonly keyword can prevent arrays from being changed.
         const names: readonly string[] = ["Dylan"];

         names.push("Jack"); // Error: Property 'push' does not exist on type 'readonly string[]'.


TypeScript can infer the type of an array if it has values.

```
const numbers = [1, 2, 3]; // inferred to type number[]
numbers.push(4); // no error
// comment line below out to see the successful assignment
numbers.push("2"); // Error: Argument of type 'string' is not assignable to parameter of type 'number'.
let head: number = numbers[0]; // no error
```


## TypeScript Tuples

A tuple is a typed array with a pre-defined length and types for each index.

```
// define our tuple
let ourTuple: [number, boolean, string];

// initialize correctly
ourTuple = [5, false, 'Coding God was here'];

```

## TypeScript Object Types

create object with assigned values types

```
const car: { type: string, model: string, year: number } = {
  type: "Toyota",
  model: "Corolla",
  year: 2009
};
```

## TypeScript Enums

An enum is a special "class" that represents a group of constants (unchangeable variables).

Enums come in two flavors string and numeric.


Unlike most TypeScript features that disappear after compilation, enums compile into real JavaScript objects at runtime.


**Numeric Enums**

By default, enums are number-based. If you don't assign values, the first member starts at 0, and each subsequent member increments by 1.
typescript

```
enum Direction {
  Up,    // 0
  Down,  // 1
  Left,  // 2
  Right, // 3
}

let move: Direction = Direction.Up; // 
```


**2. String Enums**
String enums require you to explicitly initialize every member with a string literal

```
enum Role {
  Admin = "ADMIN",
  Editor = "EDITOR",
  Viewer = "VIEWER",
}
```

## TypeScript Union Types ---   

### Union | (OR)

Union types are used when a value can be more than a single type.

Such as when a property can be a string or a number

```
function printStatusCode(code: string | number) {
  console.log(`My status code is ${code}.`)
}
printStatusCode(404);
printStatusCode('404');
```

but this will give error so wee need to know in advance
         console.log(`My status code is ${code.toUpperCase()}.`) // error: Property 'toUpperCase' does not exist on type 'string | number'. Property 'toUpperCase' does not exist on type 'number'


### Intersection Types (&) — "AND"

An intersection type merges multiple types into a single type. The resulting value must satisfy all combined types simultaneously (logical AND)

```
type Person = { name: string };
type Employee = { employeeId: number };

type StaffMember = Person & Employee;

const staff: StaffMember = {
  name: "Alice",
  employeeId: 101, // Both properties are required
};

```

type Impossible = string & number; // Resolves to: never




## TypeScript Functions

TypeScript has a specific syntax for typing function parameters and return values.

The type of the value returned by the function can be explicitly defined.

If no return type is defined, TypeScript will attempt to infer it through the types of the variables or expressions returned.

```
// the `: number` here specifies that this function returns a number
function getTime(): number {
  return new Date().getTime();
}
```

**Void Return Type**

The type void can be used to indicate a function doesn't return any value.

**Optional Parameters**
By default TypeScript will assume all parameters are required, but they can be explicitly marked as optional.

Example
```
// the `?` operator here marks parameter `c` as optional
function add(a: number, b: number, c?: number) {
  return a + b + (c || 0);
}
```
## TypeScript Casting

Casting with as
A straightforward way to cast a variable is using the as keyword, which will directly change the type of the given variable. 

      let x: unknown = 'hello';
      
      console.log((x as string).length)

Casting with <>
Using <> works the same as casting with as.

## TypeScript Classes

TypeScript classes build on standard JavaScript ES2015 classes by adding static type checking, visibility modifiers, interfaces, and abstract blueprints.

A class encapsulates data (properties) and behavior (methods). TypeScript also offers parameter properties—a shorthand that automatically creates and initializes class fields when you add a visibility modifier or readonly directly to constructor parameters

```
class User {
  // Standard property declaration
  readonly id: number;

  // Parameter property shorthand (declares & assigns `name` and `role` automatically)
  constructor(
    id: number,
    public name: string,
    private role: string = "member"
  ) {
    this.id = id;
  }

  greet(): string {
    return `Hello, ${this.name} (${this.role})`;
  }
}

const user = new User(1, "Aarav");


```
readonly. Prevents a property from being reassigned after declaration or outside the constructor

static. Attaches properties or methods to the class itself rather than instances (e.g., User.count)

Getters & Setters. Use get and set to intercept property access or add validation logic.

**Visibility modifier:**
• public (default): Accessible from anywhere—inside the class, within subclasses, and from external code.
• protected: Accessible only inside the defining class and its subclasses, blocking access from outside instances.
• private: Enforces compile-time privacy so the member can only be accessed inside the defining class.
• #field (JS runtime private): Enforces hard runtime privacy in JavaScript, hiding the field from subclasses, external code, and even reflection or bracket notation.



## Compiler & Configuration (tsconfig.json).

TypeScript code cannot run natively in standard browsers or older JavaScript engines; the TypeScript Compiler (tsc) uses a tsconfig.json file to statically type-check your code, strip away type annotations, and transpile it into standard JavaScript

Compiling translates source code into low-level machine code or bytecode, while transpiling (transcribing) converts source code from one high-level language to another.


## What JavaScript, TypeScript, and React Do
**JavaScript** (JS) executes the logic. JavaScript is the core programming language that runs natively inside web browsers and servers (via Node.js). It handles interactivity, fetches data, and manipulates the webpage. Under the hood, modern JS engines (like Chrome's V8) use a Just-In-Time (JIT) compiler to convert JS into machine code right as it runs

**TypeScript (TS)** checks your code before it runs. TypeScript is a superset of JavaScript that adds strict type checking (e.g., ensuring a variable is a number and not a string). Browsers cannot read TypeScript directly. Before your app launches, TypeScript transpiles your .ts files into plain .js files by stripping away all the type annotations and catching bugs early during development.

**React** builds the user interface. React is a JavaScript library used to create reusable UI components (like buttons, navbars, and forms). React developers usually write in JSX (a syntax that looks like HTML inside JavaScript). Because browsers do not understand JSX natively, a transpiler (like Babel or Vite) transpiles the JSX into standard JavaScript function calls that update the webpage.

         1. You write code using React (for UI components) and TypeScript (for type safety).
         
         2. A build tool transpiles it, stripping out TypeScript types and converting React's JSX into standard JavaScript.
         
         3. The browser runs the JavaScript, using its built-in JIT compiler to execute the final machine cod

## How tsc compiles TypeScript to JavaScript, strict mode flags (like strictNullChecks), and source maps.

tsc reads your project configuration from tsconfig.json and executes four main steps:

1. Parsing & AST Generation: tsc reads your .ts files and parses the syntax into an Abstract Syntax Tree (AST), flagging any syntax errors.
2. Binding: The compiler walks the AST to create symbols and connect declarations (variables, functions, classes) to their scopes.
3. Type Checking: tsc verifies that values, function calls, and assignments match their expected types
4. Transformation & Emit: tsc strips away all TypeScript-specific syntax (type annotations, interfaces, generics), down-levels modern JavaScript features to match your target setting 


Setting "strict": true in tsconfig.json is a master switch that enables a family of strict type-checking rules. 

strictNullChecks

noImplicitAny

strictFunctionTypes

alwaysStrict

# Source Maps
Because browsers and Node.js execute the compiled JavaScript rather than your original TypeScript, runtime stack traces and debugger breakpoints naturally point to .js line numbers. Source maps solve this by mapping compiled .js code back to the exact lines and columns in your .ts files.

Enabling Source Maps: Set "sourceMap": true in tsconfig.json (or pass --sourceMap to tsc)

How It Works: tsc generates a .js.map JSON file alongside each .js file and appends a comment (//# sourceMappingURL=app.js.map) at the bottom of the JavaScript output.

## tsconfig.json
A typical tsconfig.json file sits at the root of a TypeScript project and defines the compiler rules and files to include

```
{
  "compilerOptions": {
    /* Language & Environment */
    "target": "ES2022",
    "lib": ["ES2022", "DOM"],

    /* Modules */
    "module": "NodeNext",
    "moduleResolution": "NodeNext",
    "resolveJsonModule": true,
    "esModuleInterop": true,

    /* Emit (Output) */
    "rootDir": "./src",
    "outDir": "./dist",
    "sourceMap": true,

    /* Type Checking & Safety */
    "strict": true,
    "noUncheckedIndexedAccess": true,
    "forceConsistentCasingInFileNames": true,
    "skipLibCheck": true
  },
  "include": ["src/**/*"],
  "exclude": ["node_modules", "dist"]
}

```




## Generics

TypeScript generics allow you to write reusable, type-safe code by acting as placeholders (<T>) for types that are determined when the code is used. Instead of duplicating logic for every data type or losing type safety with any, generics preserve the relationship between inputs and outputs.

```
// T acts as a placeholder for whatever type is passed in
function getFirstElement<T>(items: T[]): T | undefined {
  return items[0];
}

// TypeScript infers T as 'number'
const firstNum = getFirstElement([10, 20, 30]); 

// TypeScript infers T as 'string'
const firstWord = getFirstElement(["apple", "banana"]); 

```


# Migrating from JavaScript to TypeScript. Incremental adoption strategies, handling legacy code

To migrate from JavaScript to TypeScript without halting feature development, use a bottom-up incremental adoption strategy. Start with a permissive tsconfig.json that allows JS and TS files to coexist, convert standalone utility modules first, and enforce strictness gradually

Configure a permissive baseline. Install TypeScript and initialize tsconfig.json with "allowJs": true and "strict": false. This lets existing .js files compile alongside new .ts files without breaking your build.

Start at the leaf nodes. Convert isolated, low-dependency files (such as helper utilities, constants, and data models) from .js to .ts first. Moving bottom-up prevents cascading type errors from untyped dependencies

Use JSDoc for unmigrated files. Add // @ts-check to the top of complex .js files and use JSDoc comments (@param, @returns) to get type safety without changing build pipelines or file extensions immediately.

Enforce "new code in TS" via CI. Require all new files and any touched files to be written in TypeScript, and run tsc --noEmit in your CI pipeline to prevent regressions


