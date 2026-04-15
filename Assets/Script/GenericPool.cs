
using System;
using System.Collections.Generic;
using UnityEngine;


public class GenericPool<T> where T: Component
{
    private Queue<T> _queue = new Queue<T>();

    private T _prefab;

    private Transform _parentTransform;

    private int _minSize;

    private int _maxSize;

    /// <summary>
    /// Hàm khởi tạo
    /// </summary>
    /// <param name="prefab"></param>
    /// <param name="parentTransform"></param>
    /// <param name="minSize"></param>
    /// <param name="maxSize"></param>
    public void OnInit(T prefab, Transform parentTransform, int minSize, int maxSize)
    {
        _prefab = prefab;
        _parentTransform = parentTransform;
        _minSize = minSize;
        _maxSize = maxSize;
    }
    /// <summary>
    /// Lấy từ trong pool 1 object hoặc tự tạo ra nếu pool rỗng
    /// </summary>
    /// <returns></returns>

    public T Get()
    {
        
        if(_queue.Count == 0)
        {
            return UnityEngine.Object.Instantiate(_prefab, _parentTransform);    
        }
        else
        {
            T result = _queue.Dequeue();
            result.gameObject.SetActive(true);

            return result;
        }
    }
    /// <summary>
    /// Trả lại object về pool hoặc destroy nếu pool đầy
    /// </summary>
    /// <param name="object"></param>

    public void ReturnToPool(T @object)
    {
        @object.gameObject.SetActive(false);

        if(_queue.Count < _maxSize)
        {
            _queue.Enqueue(@object);
        }
        else
        {
            UnityEngine.Object.Destroy(@object.gameObject);
        }
    }

    /// <summary>
    /// Prewarm 1 số lượng object có sẵn
    /// </summary>
    public void Prewarm()
    {
        for(int i = 0; i < _minSize; i++)
        {
            T _object =  UnityEngine.Object.Instantiate(_prefab,_parentTransform );
            _object.gameObject.SetActive(false);
            _queue.Enqueue(_object);
        }
    }
    

    public void ClearPool()
    {
        
        foreach(T @object in _queue)
        {
            if(@object == null)
            {
                continue;
            }
             UnityEngine.Object.Destroy(@object.gameObject);
        }

        
        _queue.Clear();
    }


}