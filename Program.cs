class TypeCheck{
    public enum STATUS{
        TYPE,
        NOT_TYPE
    }
    public static STATUS IsType<T>(Type t){
        if(t == typeof(T)) return STATUS.TYPE;
        return STATUS.NOT_TYPE;
    }
}

public interface IPrint<T>{
    void Print();
};

class Type1{
    public void Print(){Console.WriteLine("Type1");}
}
class Type2{
    public void Print(){Console.WriteLine("Type2");}
}

class Program{
    public static void Main(string[] args){
        Type1 t0 = new();
        Type1? t1 = new();
        Type2 t2 = new();
        t1!.Print();
        t2.Print();
        Console.WriteLine(TypeCheck.IsType<Type1>(t1.GetType()));
        Console.WriteLine(TypeCheck.IsType<Type2>(t1.GetType()));
    }
}
