# Strategy Pattern
The Strategy Pattern is a behavioral design pattern that enables an algorithm’s behavior to be selected at runtime.

# Components
## 1. Context : Acts as an intermediary between the client and the strategy, delegating tasks to the selected strategy.
    * Holds a reference to a strategy object and uses it to perform operations.
    * Allows switching strategies without changing its own code.
## 2. Strategy Interface: 
        This defines a common interface for all concrete strategies. It declares a method the context uses to execute a strategy.
## 3. Concrete Strategies: 
        These are individual classes that implement the Strategy interface. Each represents a different algorithm or way of performing a task.

# Uses
The Strategy pattern is used when an application needs to choose different behaviors or algorithms dynamically based on context.

  * Selecting different algorithms at runtime (e.g., payment methods, sorting strategies)
  * Eliminating large conditional statements (if-else or switch cases)
  * Making behavior easily extendable without modifying existing code

<img width="1040" height="469" alt="image" src="https://github.com/user-attachments/assets/b73ab8fa-95cd-4350-be8d-a3f58829e00a" />

# Advantages
This pattern improves flexibility and maintainability by separating behavior from the main logic.

  * Promotes open/closed principle by allowing new strategies to be added easily
  * Makes code cleaner and easier to maintain
  * Enables runtime behavior changes without code modification
    
# Principles and Policies
  ## Encapsulation of Variations: 
    The Strategy Pattern encapsulates the varying parts of the algorithm from the parts that stay the same. This means changes to the algorithm don’t affect the client code.
  ## Program to an Interface, not an Implementation: 
    The client interacts with the strategy through an interface, not directly with a concrete implementation. This means the client code can work with any strategy that implements the interface.
  ## Favor Composition over Inheritance: 
    Instead of inheriting behavior, the Strategy Pattern uses composition to delegate responsibility to a strategy object. This provides more flexibility in choosing the appropriate behavior.
  ## Open/Closed Principle: 
    The system should be open for extension but closed for modification. New strategies can be added without changing the context or the way client code uses the system.
  ## Single Responsibility Principle: 
    Each strategy class has a single responsibility, representing a specific algorithm or behavior. This makes them easy to understand, implement, and test.
