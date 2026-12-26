using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// Les quatre fenêtres « liste + fiche » ont les mêmes besoins de sélection.
internal static class UiBindings
{
    public static Entity? SelectedRow(DataGridView grid)
    {
        // SelectionChanged se déclenche aussi quand on vide la liste.
        if (grid.SelectedRows.Count == 0)
        {
            return null;
        }
        return grid.SelectedRows[0].DataBoundItem as Entity;
    }

    public static void SelectRow(DataGridView grid, int id)
    {
        // Après filtrage ou rechargement, l'indice de la ligne peut avoir changé.
        // On cherche donc l'identifiant de l'objet, commun à toutes les entités.
        grid.ClearSelection();
        foreach (DataGridViewRow row in grid.Rows)
        {
            var entity = row.DataBoundItem as Entity;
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
        // -1 laisse la liste sans sélection si l'élément a disparu ou est filtré.
        list.SelectedIndex = -1;
        foreach (object item in list.Items)
        {
            if (item is Entity entity && entity.Id == id)
            {
                list.SelectedItem = item;
                return;
            }
        }
    }

    public static int SelectedId(ComboBox list)
    {
        var item = list.SelectedItem as Entity;
        return item == null ? 0 : item.Id;
    }

    public static void FillClasses(ComboBox list)
    {
        foreach (HeroClass heroClass in Enum.GetValues(typeof(HeroClass)))
        {
            list.Items.Add(DisplayNames.Of(heroClass));
        }
    }

    public static void FillVenueTypes(ComboBox list, ComboBox filter, string allLabel)
    {
        filter.Items.Add(allLabel);
        foreach (VenueType type in Enum.GetValues(typeof(VenueType)))
        {
            list.Items.Add(DisplayNames.Of(type));
            filter.Items.Add(DisplayNames.Of(type));
        }
        filter.SelectedIndex = 0;
    }

    public static VenueType? SelectedVenueType(ComboBox filter)
    {
        // La première ligne du filtre signifie « tous ». Arena commence donc à l'indice 1.
        if (filter.SelectedIndex <= 0)
        {
            return null;
        }
        return (VenueType)(filter.SelectedIndex - 1);
    }
}
