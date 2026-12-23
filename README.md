A simple and lightweight save system for Unity.

### Features
- Developed with Zenject integration.
- JSON-based data persistence.
- Supports multiple save data types.
- Easy to extend with custom save classes (classes only, structs are not supported).

### Usage Notes
- Add new save types to the `SaveType` enum.
- Create new save classes for additional data types.
- Register all new save classes and their corresponding `SaveType` entries in the `InitializeMapping` method.
- Using `SaveService` at the `ProjectContext` level with Zenject is recommended.

### Limitations
- JSON data encryption is not implemented.
