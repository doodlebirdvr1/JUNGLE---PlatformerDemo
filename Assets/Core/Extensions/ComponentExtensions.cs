using UnityEngine;

public static class ComponentExtensions
{
    /// <summary>
    /// Adds a new component of type <typeparamref name="T"/> to the GameObject associated with the specified <see cref="Component"/>.
    /// </summary>
    /// <typeparam name="T">The type of component to add.</typeparam>
    /// <param name="component">The component whose associated GameObject the method adds the new component to.</param>
    /// <returns>The newly added component of type <typeparamref name="T"/>. Returns null if the input component is null.</returns>
    public static T AddComponent<T>(this Component component) where T : Component
    {
        if (component == null)
        {
            Debug.LogError("Component is null. Cannot add component.");
            return null;
        }

        return component.gameObject.AddComponent<T>();
    }

    /// <summary>
    /// Retrieves an existing component of type <typeparamref name="T"/> from the specified <see cref="Component"/>.
    /// If the component does not exist, it adds a new one to the associated GameObject.
    /// </summary>
    /// <typeparam name="T">The type of component to retrieve or add.</typeparam>
    /// <param name="component">The component from which the method searches for or adds the specified component type.</param>
    /// <returns>The existing or newly added component of type <typeparamref name="T"/>. Returns null if the input component is null.</returns>
    public static T GetOrAddComponent<T>(this Component component) where T : Component
    {
        if (component == null)
        {
            Debug.LogError("Component is null. Cannot add or get component.");
            return null;
        }

        T existingComponent = component.GetComponent<T>();
        if (existingComponent != null)
        {
            return existingComponent;
        }

        return component.gameObject.AddComponent<T>();
    }
}
