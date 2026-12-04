namespace Nona9614.Staquia;

/// <summary>
/// An object a <see cref="LexicalList{TId, TItem}" /> can store: it has an <see cref="Id" /> and a
/// <see cref="Position" /> string, the column to save. To store a class you can't change (an EF Core entity, a record
/// from another library), pass functions to the list constructor instead.
/// </summary>
/// <typeparam name="TId">The type of the id.</typeparam>
public interface IPositioned<out TId>
    where TId : notnull
{
    /// <summary>The id of the object, unique in the list.</summary>
    TId Id { get; }

    /// <summary>The position string: the list reads it when it loads the rows and writes it on every change.</summary>
    string Position { get; set; }
}
