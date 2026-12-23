using UnityEngine;
using Interaction = ScreenInteractionController.ScreenInteraction;

////// TEACHER! I recommend writing all the method definitions first, and their bodies second
/// This will make it far easier to write methods that call each other
/// You can also discuss what each method is supposed to do before implementing it


// <T> represents a generic type
// It allows us to use T in place of a data type while writing this class
// When we inherit from this class, we will specify the actual type for T
// Therefore, whatever code we write using type T must work with our intended implementation of T
// Here, we only want T to be a type that inherits from GamePiece
// We declare this by saying 'where T : GamePiece'
// i.e. "A game grid, with a generic type T, where type T inherits from GamePiece"
// The letter 'T' is not special, we could use any other letter or name inside <>
// But 'T' is conventional for generic types
public abstract class GameGrid<T> : MonoBehaviour where T : GamePiece
{
    public int gridSize = 9;

    public int gridSizeHalf => gridSize / 2;

    // The prefab for the type of piece this grid will manage
    [SerializeField] protected T prefabPiece;

    // The currently selected piece, if any
    protected T pieceSelected;

    // The grid component attached to this GameObject
    protected Grid grid;

    // The internal array storing the pieces at each grid coordinate
    // [,] indicates a 2D array - just like a normal array but with 2 coordinates instead of 1
    // pieces[2, 4] would access the piece at column 2, row 4 in the grid array
    protected T[,] pieces;

    // The coordinate where the currently selected piece was picked up from
    protected Vector3Int coordPickup;

    /// <summary>
    /// How the grid should fill itself with pieces at the start of the game or when resetting.
    /// </summary>
    public abstract void FillGrid();

    /// <summary>
    /// What should occur immediately before a piece is assigned to a new location.
    /// </summary>
    /// <param name="coordPlacement">The coordinate where the piece is about to be placed</param>
    protected abstract void OnPiecePlacementBefore(Vector3Int coordPlacement);

    /// <summary>
    /// What should occur immediately after a piece has been assigned to a new location.
    /// </summary>
    /// <param name="coordPlacement">The coordinate where the piece has just been placed</param>
    protected abstract void OnPiecePlacementAfter(Vector3Int coordPlacement);

    void Start()
    {
        grid = GetComponent<Grid>();
        pieces = new T[gridSize, gridSize];
        FillGrid();
    }

    /// <summary>
    /// Check if a given grid coordinate is within the size of the game grid
    /// </summary>
    /// <param name="coord"></param>
    /// <returns></returns>
    public bool ValidCoord(Vector3Int coord)
    {
        return coord.x >= -gridSizeHalf && coord.x <= gridSizeHalf &&
                coord.y >= -gridSizeHalf && coord.y <= gridSizeHalf;
    }

    /// <summary>
    /// Attempt to select a piece based on the given screen interaction
    /// </summary>
    /// <param name="interaction"></param>
    public void TrySelectPiece(Interaction interaction)
    {
        // If we have a selected piece already, or the interaction is ending, do nothing
        if (pieceSelected || !interaction.isPressed)
            return;

        // Convert the world position of the interaction to a grid coordinate
        Vector3Int coord = grid.WorldToCell(interaction.GetWorldPosition(Camera.main));

        // Attempt to get the piece at the calculated grid coordinate
        pieceSelected = GetPieceAtCoord(coord);

        // If we found a piece, store the pickup coordinate for later use
        if (pieceSelected)
        {
            coordPickup = coord;
        }
    }

    /// <summary>
    /// Update the position of the currently selected piece based on a screen interaction
    /// </summary>
    /// <param name="interaction"></param>
    public void UpdateSelectedPiece(Interaction interaction)
    {
        // If there is no piece currently selected, do nothing
        if (!pieceSelected)
            return;

        // If the interaction has ended, drop the selected piece
        if (!interaction.isPressed)
        {
            DropSelectedPiece();
            return;
        }

        // Otherwise, update the piece's position to follow the interaction
        Vector3 pos = interaction.GetWorldPosition(Camera.main);
        pos.z = 0;
        pieceSelected.transform.position = pos;
    }

    public void DropSelectedPiece()
    {
        // If there is no piece currently selected, do nothing
        if (!pieceSelected)
            return;

        // Find the landing spot based on the current position of the selected piece
        Vector3 landingPos = pieceSelected.transform.position;

        // Determine which grid cell corresponds to the landing position
        Vector3Int coordLanding = grid.WorldToCell(landingPos);

        // Snap the selected piece to the center of the landing cell (visual update only)
        SnapToCoordCentre(pieceSelected.transform, coordLanding);

        // If the new cell is the same as the pickup cell, no actual change is happening
        // We can stop here after snapping the piece into place
        // This ensures we only update memory if the piece has actually moved to a new cell
        if (coordLanding == coordPickup)
            return;

        // Clear the piece from the pickup position
        AssignPieceToCoord(null, coordPickup);

        // Signal the grid contents are about to change at the given coordinate
        OnPiecePlacementBefore(coordLanding);

        // Set the moved piece internally
        AssignPieceToCoord(pieceSelected, coordLanding);

        // Signal the grid contents are done changing at the given coordinate
        OnPiecePlacementAfter(coordLanding);

        // De-select the piece
        pieceSelected = null;
    }

    /// <summary>
    /// Returns the game piece at the grid coordinate given, based on the internal array of pieces. 
    /// </summary>
    /// <param name="coord"></param>
    /// <returns></returns>
    public T GetPieceAtCoord(Vector3Int coord)
    {
        // When we implement and use this, T will be replaced with the type we want
        // This means we don't need to manually cast, e.g. 'Jewel jewel = (Jewel)GetPieceAtCoord(coord);'

        // If the coordinate is not valid, return null immediately
        if (!ValidCoord(coord))
            return null;

        // We have to offset by half the grid, because it is centered around (0,0)
        // Otherwise, we would be accessing negative indices in the array (impossible)
        return pieces[coord.x + gridSizeHalf, coord.y + gridSizeHalf];
    }

    /// <summary>
    /// Set the given piece at the given grid coordinate in memory.
    /// </summary>
    /// <param name="piece"></param>
    /// <param name="coord"></param>
    protected void AssignPieceToCoord(T piece, Vector3Int coord)
    {
        pieces[coord.x + gridSizeHalf, coord.y + gridSizeHalf] = piece;
    }

    /// <summary>
    /// Visually place a transform in the centre of the grid square at the coordinate given
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="coord"></param>
    protected void SnapToCoordCentre(Transform transform, Vector3Int coord)
    {
        transform.position = grid.GetCellCenterWorld(coord);
    }

    /// <summary>
    /// Assigns the piece to the given coordinate in memory and snaps it to the centre of the grid square visually.
    /// </summary>
    /// <param name="piece"></param>
    /// <param name="coord"></param>
    protected void AssignAndSnapToCoord(T piece, Vector3Int coord)
    {
        AssignPieceToCoord(piece, coord);
        SnapToCoordCentre(piece.transform, coord);
    }
}

