using System.Runtime.Serialization;

public interface IClickableRMB
{
    void OnRMBPressed();
    void OnRMBReleased() { }
}
public interface IDraggable
{
    void OnLMBDown (Board board, ref Element currentlyHeld);
    void OnLMBReleased() { }
}