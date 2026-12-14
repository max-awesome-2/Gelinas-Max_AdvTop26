

/// <summary>
/// Determines how this binding will combine with other bindings assigned to the same attribute. Follows BEDMAS.
/// </summary>
public enum BindingCombine
{
    // note that this is in order of priority
    // might be wise to add brackets later
    Add,
    Subtract,
    Multiply,
    Divide
}

public enum VecBindingRotationMode
{
    /// <summary>
    /// Rotates binding output by movementDirection before applying to position.
    /// </summary>
    Relative,

    /// <summary>
    /// Doesn't take movementDirection into account.
    /// </summary>
    Absolute

}