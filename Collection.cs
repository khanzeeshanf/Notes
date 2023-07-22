/*
HashSet, HashMap, and Hashtable are all collection classes in 

HashSet does not allow duplicate elements. 
It is implemented using a hash table,
which is a data structure that maps keys to values using a hash function.
The hash function is used to calculate an index into the hash table, where the element is stored.

HashMap allows duplicate keys, but not duplicate values. 
It is also implemented using a hash table, 
but the keys are used to both store the element and to calculate the index into the hash table.

Hashtable is a legacy class that is not thread-safe.
It is implemented using a synchronized hash table, 
which means that only one thread can access the hash table at a time.

A Hashtable is a collection that stores key-value pairs in a hash table,
using the key as the hash value. It is thread-safe and allows null values, 
but it does not allow null keys and does not allow duplicate keys. 

It is not type-safe and has a slower performance compared to Dictionary.

Hashtable is available in .NET 1.0 and above. It is slower and less efficient than the other two options, and it is not recommended for use in new code.


A Dictionary is a generic collection that stores key-value pairs in a hash table, 
using the key as the hash value.
It is not thread-safe and does not allow null keys or null values.
It does not allow duplicate keys. 
Dictionary is available in .NET 2.0 and above. 
It is type-safe, faster, and more efficient than a hashtable, and it is the recommended choice for new code.
A HashSet is a generic collection that stores a set of values in a hash table.
It does not allow null values but does allow null elements. 
It does not allow duplicate elements. 

It is thread-safe and type-safe. HashSet has faster performance compared to Dictionary. HashSet is available in .NET 3.5 and above.

why fast
HashSet does not allow duplicate elements.
This means that the hash function only needs to be executed once for each element that is added to the HashSet. 
In contrast, Dictionary allows duplicate keys, so the hash function needs
to be executed twice for each element that is added to the Dictionary: once to calculate the index into the hash table,
and then again to check if the key already exists.


HashSet is thread-safe. This means that multiple threads can access the HashSet at the same time without causing any problems.
In contrast, Dictionary is not thread-safe, so only one thread can access the Dictionary at a time. 
This can lead to performance bottlenecks if multiple threads are trying to access the Dictionary at the same time.


*/

HashSet<string> myhash = new HashSet<string>();
 
        // Add the elements in HashSet
        // Using Add method
        myhash.Add("C");
        myhash.Add("C++");
        myhash.Add("C#");

 myhash.Remove("Ruby");



