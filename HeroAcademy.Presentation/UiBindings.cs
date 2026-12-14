// Presentation / UiBindings.cs
// Retrouve une ligne ou un élément de liste par son identifiant après un rechargement de
// l’écran.

using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

internal static class UiBindings
{
    public static void SelectRow(DataGridView grid, int id)
    {
        grid.ClearSelection();
        foreach (DataGridViewRow row in grid.Rows)
        {
            // La ligne de grille contient une référence à l’objet du modèle : son Id permet de
            // retrouver la sélection.
            Entity? entity = row.DataBoundItem as Entity;
            if (entity != null && entity.Id == id)
            {
                row.Selected = true;
                grid.CurrentCell = row.Cells[0];
                return;
            }
        }
    }

    public static void SelectEntity(ComboBox list, int id)
    {
        // Commence avec une sélection vide, puis cherche l’objet dont l’identifiant correspond.
        list.SelectedIndex = -1;
        foreach (object item in list.Items)
        {
            Entity? entity = item as Entity;
            if (entity != null && entity.Id == id)
            {
                list.SelectedItem = item;
                return;
            }
        }
    }

}
