using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

internal static class UiBindings
{
    public static void SelectRow(DataGridView grid, int id)
    {
        grid.ClearSelection();
        foreach (DataGridViewRow row in grid.Rows)
        {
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
