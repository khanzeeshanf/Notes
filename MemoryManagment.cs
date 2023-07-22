/*
Garbage collection (GC) is a memory management technique used in many programming languages,
including C#. GC automatically manages the allocation and release of memory for objects in an application. 
This means that you do not need to worry about manually freeing memory for objects that are no longer needed.

Benefits of garbage collection:
        Automatic memory management: 
        Prevention of memory leaks
Drawbacks of garbage collection:
        Overhead-periodically scan the application's memory, and this can take some time.
        Unpredictability:
To optimize the performance of the garbage collector, 

the managed heap is divided into three generations, 0, 1, and 2,
so it can handle long-lived and short-lived objects separately. 
The garbage collector stores new objects in generation 0.

Unmanaged resources
However, unmanaged resources require explicit cleanup.
The most common type of unmanaged resource is an object that wraps an operating system resource,
such as a file handle, window handle, or network connection

Although the garbage collector can track the lifetime of a managed object that encapsulates an unmanaged resource, 
it doesn't have specific knowledge about how to clean up the resource.

If your types use unmanaged resources, you should do the following:

Implement the dispose pattern. This requires that you provide an IDisposable.
Dispose implementation to enable the deterministic release of unmanaged resources. 
A consumer of your type calls Dispose when the object (and the resources it uses) are no longer needed.
The Dispose method immediately releases the unmanaged resources.


        

 
*/
