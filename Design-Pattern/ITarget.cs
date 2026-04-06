namespace Design_Pattern;
// The ITarget defines the domain-specific interface used by the client code.
// This interface needs to be implemented by the Adapter.
// The client can only see this interface i.e. the class which implements the 
public interface ITarget
{
    void ProcessCompanySalary(string[,] employeesArray);
}