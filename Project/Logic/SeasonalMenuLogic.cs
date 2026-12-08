
public class SeasonalMenuLogic
{
    public bool IsValidSelection(
        List<SeasonalMenuItem> selectedItems,
        int courseCount)
    {
        if (selectedItems == null)
            return false;

        if (selectedItems.Any(x => x.CourseType == "Main") == false)
            return false;

        if (courseCount == 2)
        {
            return selectedItems.Count == 2 &&
                   (
                       selectedItems.Any(x => x.CourseType == "Starter") &&
                       selectedItems.Any(x => x.CourseType == "Main")
                       ||
                       selectedItems.Any(x => x.CourseType == "Main") &&
                       selectedItems.Any(x => x.CourseType == "Dessert")
                   );
        }

        if (courseCount == 3)
        {
            return selectedItems.Count == 3 &&
                   selectedItems.Any(x => x.CourseType == "Starter") &&
                   selectedItems.Any(x => x.CourseType == "Main") &&
                   selectedItems.Any(x => x.CourseType == "Dessert");
        }

        return false;
    }
}
