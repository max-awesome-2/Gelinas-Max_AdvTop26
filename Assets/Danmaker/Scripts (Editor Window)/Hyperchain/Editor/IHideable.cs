/// <summary>
/// Represents an item that can be hidden / shown.
/// </summary>
public interface IHideable
{
    /// <summary>
    /// Is called when this element is hidden.
    /// </summary>
    public void PerformOnHidden();

    /// <summary>
    /// Is called when this element is revealed.
    /// </summary>
    public void PerformOnRevealed();
}
