namespace CatalogApi.Model
{
    public class MediaItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty; 
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
    }
}


namespace CatalogApi.Model
{
    public class CatalogContext
    {
        private List<MediaItem> _items = [];
        private int _nextId;

        public List<MediaItem> GetAll() => _items;

        public MediaItem? GetById(int id) =>
            _items.FirstOrDefault(i => i.Id == id);

        public MediaItem Add(string title, string author, int year, string genre)
        {
            var newItem = new MediaItem
            {
                Id = ++_nextId,
                Title = title,
                Author = author,
                Year = year,
                Genre = genre
            };
            _items.Add(newItem);
            return newItem;
        }
    }
}

using CatalogApi.Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<CatalogContext>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
