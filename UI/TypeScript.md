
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




