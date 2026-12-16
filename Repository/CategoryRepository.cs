using AppMAUIGallery.Models;
<<<<<<< HEAD
<<<<<<< HEAD
<<<<<<< HEAD
using AppMAUIGallery.Views.Components.Forms;
using AppMAUIGallery.Views.Components.Mains;
using AppMAUIGallery.Views.Components.Visuals;
=======
using AppMAUIGallery.Views.Components.Mains;
>>>>>>> 9bfabc3ddadc9f62805cbeccecd8fbf226d9aedf
=======
using AppMAUIGallery.Views.Components.Mains;
>>>>>>> 9bfabc3ddadc9f62805cbeccecd8fbf226d9aedf
=======
using AppMAUIGallery.Views.Components.Mains;
>>>>>>> ef6ca17c001850d25916b2160b21be06d86ea2a5
using AppMAUIGallery.Views.Layouts;

namespace AppMAUIGallery.Repository
{
    public class CategoryRepository
    {
        public List<Category> GetCategories()
        {
            return new List<Category>
            {
                new Category
                {
                    Title = "Layouts",
                    Components = new List<Component>
                    {
                        new Component
                        {
                            Title = "StackLayout",
                            Description = "A layout that positions child elements in a single line, either horizontally or vertically.",
                            Page = typeof(StackLayoutPage)
                        },
                        new Component
                        {
                            Title = "Grid",
                            Description = "A layout that organizes child elements in a tabular structure of rows and columns.",
                            Page = typeof(GridLayoutPage)
                        },
                        new Component
                        {
                            Title = "AbsoluteLayout",
                            Description = "A layout that positions child elements at absolute positions.",
                            Page = typeof(AbsoluteLayoutPage)
                        },
                        new Component
                        {
                            Title = "FlexLayout",
                            Description = "A layout that arranges child elements in a flexible way, allowing them to grow and shrink.",
                            Page = typeof(FlexLayoutPage)
                        }
                    }
                },
                new Category
                {
                    Title = "Controls",
                    Components = new List<Component>
                    {
                        new Component
                        {
                            Title = "Button",
                            Description = "A control that can be clicked to perform an action.",
                            //Page = new Views.Controls.ButtonPage()
                        },
                        new Component
                        {
                            Title = "Label",
                            Description = "A control that displays text.",
                            //Page = new Views.Controls.LabelPage()
                        }
                    }
                },
                new Category
                {
                    Title = "Components",
                    Components = new List<Component>
                    {
                        new Component
                        {
                            Title = "BoxView",
                            Description = "A control that displays a rectangle of a specified color.",
                            Page = typeof(BoxViewPage)
                        },
                        //new Component
                        //{
                        //    Title = "ListView",
                        //    Description = "A control that displays a scrollable list of data items.",
                        //    //Page = new Views.Data.ListViewPage()
                        //},
                        //new Component
                        //{
                        //    Title = "CollectionView",
                        //    Description = "A control that displays a collection of data items in a flexible layout.",
                        //    //Page = new Views.Data.CollectionViewPage()
                        //}
<<<<<<< HEAD
                        new Component
                        {
                            Title = "Label",
                            Description = "Apresenta um texto na tela",
                            Page = typeof(LabelPageView)
                        },
                        new Component
                        {
                            Title = "Button",
                            Description = "Apresenta um butão na tela",
                            Page = typeof(ButtonPage)
                        },
                        new Component
                        {
                            Title = "Image",
                            Description = "Aparece uma imagem na tela",
                            Page= typeof(ImagePage)
                        },
                        new Component
                        {
                            Title = "ImageButton",
                            Description = "Imagem que pode ser clicada de maneira nativa",
                            Page = typeof(ImageButtonPage)
                        }
                    }
<<<<<<< HEAD
<<<<<<< HEAD
                },
                new Category
                {
                    Title = "Visuals",
                    Components = new List<Component>
                    {
                        new Component
                        {
                            Title = "Shapes",
                            Description = "A control that displays geometric shapes.",
                            //Page = new Views.Visuals.ShapesPage()
                        },
                        new Component
                        {
                            Title = "Brushes",
                            Description = "A control that applies brushes to elements.",
                            //Page = new Views.Visuals.BrushesPage()
                        },
                        new Component
                        {
                            Title = "Frame",
                            Description = "A control that displays a frame around its content.",
                            Page = typeof(FramePage)
                        },
                        new Component
                        {
                            Title = "Border",
                            Description = "A control that displays a border around its content.",
                            Page = typeof(BorderPage)
                        },
                        new Component
                        {
                            Title = "Shadow",
                            Description = "A control that displays a shadow behind its content.",
                            Page = typeof(ShadowPage)
                        }

                    }
                },
                new Category
                {
                    Title = "Forms",
                    Components = new List<Component>
                    {
                        new Component
                        {
                            Title = "Entry",
                            Description = "A control that allows the user to enter and edit text.",
                            Page = typeof(EntryPage)
                        },
                        new Component
                        {
                            Title = "Editor",
                            Description = "A control that allows the user to enter and edit multi-line text.",
                            Page = typeof(EditorPage)
                        },
                        new Component
                        {
                            Title = "Picker",
                            Description = "A control that allows the user to select an item from a list.",
                            //Page = typeof(PickerPage)
                        },
                        new Component
                        {
                            Title = "CheckBox",
                            Description = "A control that allows the user to select or deselect an option.",
                            Page = typeof(CheckBoxPage)
                        },
                        new Component
                        {
                            Title = "RadioButton",
                            Description = "A control that allows the user to select one option from a group of options.",
                            Page = typeof(RadioButtonPage)
                        },
                        new Component
                        {
                            Title = "Switch",
                            Description = "A control that allows the user to toggle between two states.",
                            Page = typeof(SwitchPage)
                        },
                        new Component
                        {
                            Title = "Stepper",
                            Description = "",
                            Page = typeof(StepperPage)
                        },
                        new Component
                        {
                            Title = "Slider",
                            Description = "A control that allows the user to select a value from a range.",
                            Page = typeof(SliderPage)
                        },
                        new Component
                        {
                            Title = "TimePicker",
                            Description = "A control that allows the user to select a time.",
                            Page = typeof(TimePickerPage)
                        },
                        new Component
                        {
                            Title = "DatePicker",
                            Description = "A control that allows the user to select a date.",
                            Page = typeof(DatePickerPage)
                        },
                        new Component
                        {
                            Title = "SearchBar",
                            Description = "A control that allows the user to enter a search query.",
                            Page = typeof(SearchBarPage)
                        },
                        new Component
                        {
                            Title = "Picker",
                            Description = "A control that allows the user to select an item from a list.",
                            Page = typeof(PickerPage)
                        }
                    }
=======
>>>>>>> 9bfabc3ddadc9f62805cbeccecd8fbf226d9aedf
=======
>>>>>>> 9bfabc3ddadc9f62805cbeccecd8fbf226d9aedf
=======
                    }
>>>>>>> ef6ca17c001850d25916b2160b21be06d86ea2a5
                }
            };
        }
    }
}
