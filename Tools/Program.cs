using Tools.Collections;

var genericList = new GenericList<string>();


genericList.AddItem("Hello World 0");
genericList.AddItem("Hello World 1");
genericList.AddItem("Hello World 2");

genericList.DeleteItem(0);


//Console.WriteLine(genericList.GetItem(0));
Console.WriteLine(genericList.GetItem(1));
Console.WriteLine(genericList.GetItem(2));
