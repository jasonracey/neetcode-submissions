public class DynamicArray 
{
    int[] arr;
    int size = 0;
    int capacity = 0;

    public DynamicArray(int capacity) 
    {
        this.capacity = capacity;
        arr = new int[capacity];
    }

    public int Get(int i)
    {
        return arr[i];
    }

    public void Set(int i, int n) 
    {
        arr[i] = n;
    }

    public void PushBack(int n) 
    {
        if (size == arr.Length)
        {
            Resize();
        }
        arr[size] = n;
        size++;
    }

    public int PopBack() 
    {
        var num = arr[size - 1];
        size--;
        return num;
    }

    public void Resize()
    {
        capacity *= 2;
        var tmp = new int[capacity];
        for (int i = 0; i < arr.Length; i++)
        {
            tmp[i] = arr[i];
        }
        arr = tmp;
    }

    public int GetSize() 
    {
        return size;
    }

    public int GetCapacity() 
    {
        return capacity;
    }
}
