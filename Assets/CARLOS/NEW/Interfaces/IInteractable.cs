// An interface acts like a contract.
// Any class that promises to be 'IInteractable' must write its own 'Interact()' function.
public interface IInteractable
{
    // No code is written here inside curly braces. 
    // It is just a promise that the function exists.
    void Interact();
}