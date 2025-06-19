# WhereIn Functionality - Filter with Multiple Values

## Overview
The new **WhereIn** functionality allows you to filter Azure Table Storage entities by checking if a property matches any value from a list. This is equivalent to the SQL `IN` operator and is implemented using Azure Table Storage's `OR` conditions.

## Methods Available

### `WhereIn(propertyName, propertyValues, propertyType?)`
Adds a WHERE IN clause as the first filter condition.

### `AndWhereIn(propertyName, propertyValues, propertyType?)`
Adds an AND WHERE IN clause to an existing query.

### `OrWhereIn(propertyName, propertyValues, propertyType?)`
Adds an OR WHERE IN clause to an existing query.

## Usage Examples

### Basic WhereIn Usage
```csharp
// Filter by multiple character names
var characterNames = new[] { "Warrior123", "Mage456", "Archer789" };

var characters = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
    .ToArrayAsync(cancellationToken);
```

### WhereIn with Different Data Types
```csharp
// Filter by multiple user IDs (GUIDs)
var userIds = new[]
{
    Guid.Parse("11111111-1111-1111-1111-111111111111"),
    Guid.Parse("22222222-2222-2222-2222-222222222222"),
    Guid.Parse("33333333-3333-3333-3333-333333333333")
};

var characters = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.UserId), 
                userIds.Select(id => id.ToString()), 
                typeof(Guid))
    .ToArrayAsync(cancellationToken);
```

### Combining WhereIn with Regular Where Conditions
```csharp
// Get active characters with specific names
var characterNames = new[] { "Tank1", "Healer2", "DPS3", "Support4" };

var activeCharacters = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
    .AndWhere("IsActive", "true", typeof(bool))
    .ToArrayAsync(cancellationToken);
```

### Multiple WhereIn Conditions
```csharp
// Complex filtering with multiple IN conditions
var allowedCharacterNames = new[] { "Tank1", "Healer1", "DPS1" };
var allowedUserIds = new[]
{
    Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
    Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb")
};

var characters = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), allowedCharacterNames)
    .AndWhereIn(nameof(GuildCharacterRelation.UserId), 
                allowedUserIds.Select(id => id.ToString()), 
                typeof(Guid))
    .ToArrayAsync(cancellationToken);
```

### OrWhereIn for Alternative Conditions
```csharp
// Get characters by names OR specific levels
var highLevelCharacterNames = new[] { "EliteWarrior", "MasterMage" };
var specificLevels = new[] { "50", "60", "70" };

var characters = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), highLevelCharacterNames)
    .OrWhereIn("Level", specificLevels, typeof(int))
    .ToArrayAsync(cancellationToken);
```

## Integration with System.Linq.Async

WhereIn works seamlessly with all System.Linq.Async methods:

### Existence Checking
```csharp
// Check if any of these characters exist
var hasAnyCharacters = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
    .AnyAsync(cancellationToken);
```

### Counting
```csharp
// Count characters with specific names
var count = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
    .CountAsync(cancellationToken);
```

### Getting First Match
```csharp
// Get first character from the list
var firstCharacter = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
    .FirstOrDefaultAsync(cancellationToken);
```

### Pagination
```csharp
// Paginated results with WhereIn
var paginatedCharacters = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
    .Skip(skip)
    .Take(take)
    .ToArrayAsync(cancellationToken);
```

### Creating Dictionaries
```csharp
// Create a dictionary from filtered results
var characterDict = await _client
    .AsQueryable()
    .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
    .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
    .ToDictionaryAsync(
        x => x.CharacterId,
        x => x.CharacterName,
        cancellationToken);
```

## Repository Examples

### GuildCharacterRelationRepository Methods

```csharp
/// <summary>
/// Gets characters in a guild by multiple character names using WhereIn.
/// </summary>
public async Task<GuildCharacterRelation[]> GetCharactersByNamesAsync(
    Guid guildId, 
    IEnumerable<string> characterNames, 
    CancellationToken cancellationToken = default)
    => await _client
        .AsQueryable()
        .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
        .AndWhereIn(nameof(GuildCharacterRelation.CharacterName), characterNames)
        .ToArrayAsync(cancellationToken);

/// <summary>
/// Gets characters belonging to multiple users in a guild using WhereIn.
/// </summary>
public async Task<GuildCharacterRelation[]> GetCharactersByUserIdsAsync(
    Guid guildId, 
    IEnumerable<Guid> userIds, 
    CancellationToken cancellationToken = default)
    => await _client
        .AsQueryable()
        .Where(nameof(GuildCharacterRelation.PartitionKey), guildId.ToString())
        .AndWhereIn(nameof(GuildCharacterRelation.UserId), 
                    userIds.Select(id => id.ToString()), 
                    typeof(Guid))
        .ToArrayAsync(cancellationToken);
```

## Technical Implementation

### How It Works
Since Azure Table Storage doesn't have a native `IN` operator, the WhereIn functionality:

1. Takes a list of values to match against
2. Creates individual equality conditions for each value
3. Combines them with `OR` operators
4. Wraps complex conditions in parentheses when needed

### Example Generated Filter
```csharp
// Input: WhereIn("Name", ["Value1", "Value2", "Value3"])
// Generated filter: Name eq 'Value1' or Name eq 'Value2' or Name eq 'Value3'

// Input: Where("PartitionKey", "guild123").AndWhereIn("Name", ["Value1", "Value2"])
// Generated filter: PartitionKey eq 'guild123' and (Name eq 'Value1' or Name eq 'Value2')
```

## Type Support

WhereIn supports all the same data types as the regular Where methods:

- **Strings**: Automatically quoted
- **GUIDs**: Formatted as `guid'value'`
- **DateTimes**: Formatted as `datetime'value'`
- **Booleans**: Converted to lowercase
- **Numeric types**: Used as-is (int, long, double, decimal, etc.)

## Best Practices

### 1. Use Appropriate Batch Sizes
```csharp
// Good: Reasonable number of values
var recentCharacters = new[] { "Char1", "Char2", "Char3", "Char4", "Char5" };

// Consider: Very large lists might impact performance
// var hugeList = Enumerable.Range(1, 1000).Select(i => $"Char{i}").ToArray();
```

### 2. Combine with Partition Key Filtering
```csharp
// Good: Always start with partition key for best performance
var results = await _client
    .AsQueryable()
    .Where(nameof(Entity.PartitionKey), partitionKey) // Partition key first
    .AndWhereIn(nameof(Entity.Name), names)           // Then WhereIn
    .ToArrayAsync();
```

### 3. Use Appropriate Async LINQ Methods
```csharp
// Use AnyAsync for existence checks (more efficient than ToListAsync().Any())
var exists = await query.AndWhereIn("Name", names).AnyAsync();

// Use CountAsync for counting (more efficient than ToListAsync().Count)
var count = await query.AndWhereIn("Name", names).CountAsync();

// Use FirstOrDefaultAsync for single results
var first = await query.AndWhereIn("Name", names).FirstOrDefaultAsync();
```

## Error Handling

The WhereIn methods include comprehensive validation:

- **Empty list**: Throws `ArgumentException`
- **Null list**: Throws `ArgumentNullException`
- **Null/empty property name**: Throws `ArgumentException`
- **Using AndWhereIn/OrWhereIn without previous filter**: Throws `InvalidOperationException`

```csharp
// This will throw an exception
var emptyList = Array.Empty<string>();
query.WhereIn("Name", emptyList); // ArgumentException

// This will also throw an exception
query.AndWhereIn("Name", names); // InvalidOperationException if no previous Where
```

## Performance Considerations

1. **Partition Key**: Always filter by partition key first for optimal performance
2. **List Size**: Smaller lists perform better than very large ones
3. **Index Usage**: Azure Table Storage will use available indexes
4. **Result Materialization**: Use appropriate async LINQ methods (`AnyAsync`, `CountAsync`, etc.) instead of materializing full results when possible

## Summary

The WhereIn functionality provides a powerful and intuitive way to filter by multiple values while maintaining:

- **Fluent API**: Method chaining with `.AndWhereIn()` and `.OrWhereIn()`
- **Type Safety**: Strong typing with compile-time validation
- **Performance**: Efficient query generation and lazy evaluation
- **Integration**: Seamless work with System.Linq.Async methods
- **Flexibility**: Support for all data types and complex query combinations

This enhancement makes the WildGrowth TableSet API even more powerful and developer-friendly, bringing it closer to the familiar experience of Entity Framework while maintaining the performance benefits of Azure Table Storage.
