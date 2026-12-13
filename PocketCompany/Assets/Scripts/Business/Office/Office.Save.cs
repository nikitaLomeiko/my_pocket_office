using System.Linq;
using PocketCompany.Business.Save;

namespace PocketCompany.Business
{
    public sealed partial class Office
    {
        public OfficeSave ToSave()
        {
            var save = new OfficeSave
            {
                hubId = Hub.Id,
                activeId = ActiveInstance.Id,
                nextRoomId = _nextRoomId
            };

            foreach (var room in _rooms)
            {
                var roomSave = new RoomSave
                {
                    id = room.Id,
                    roomItem = room.Room.Id,
                    placed = room.IsPlaced,
                    gridA = room.GridA,
                    gridB = room.GridB,
                    wallpaper = room.Wallpaper.Key,
                    floor = room.Floor.Key
                };

                foreach (var placed in room.Layout.Items)
                {
                    roomSave.furniture.Add(new FurnitureSave { item = placed.Item.Id, cellA = placed.CellA, cellB = placed.CellB, facing = placed.Facing });
                }

                foreach (var placed in room.Layout.WallItems)
                {
                    roomSave.wallItems.Add(new WallItemSave { item = placed.Item.Id, wall = (int)placed.Wall, cell = placed.Cell });
                }

                save.rooms.Add(roomSave);
            }

            save.furniture.AddRange(_furniture.Select(pair => new CountSave { id = pair.Key, count = pair.Value }));
            save.wallItems.AddRange(_wallItems.Select(pair => new CountSave { id = pair.Key, count = pair.Value }));
            save.finishes.AddRange(_finishes.Select(finish => finish.Key));
            return save;
        }

        public void Restore(OfficeSave save)
        {
            _rooms.Clear();
            _furniture.Clear();
            _wallItems.Clear();
            _finishes.Clear();

            var finishes = RoomFinishCatalog.Wallpapers.Concat(RoomFinishCatalog.Floors).ToList();

            foreach (var roomSave in save.rooms)
            {
                var item = RoomCatalog.All.FirstOrDefault(room => room.Id == roomSave.roomItem);

                if (item == null)
                {
                    continue;
                }

                var instance = new RoomInstance(roomSave.id, item, this);
                _rooms.Add(instance);

                if (roomSave.placed)
                {
                    instance.PlaceAt(roomSave.gridA, roomSave.gridB);
                }

                ApplySaved(instance, finishes.FirstOrDefault(finish => finish.Key == roomSave.wallpaper));
                ApplySaved(instance, finishes.FirstOrDefault(finish => finish.Key == roomSave.floor));

                foreach (var placed in roomSave.furniture)
                {
                    var furniture = FurnitureCatalog.All.FirstOrDefault(candidate => candidate.Id == placed.item);

                    if (furniture != null)
                    {
                        instance.Layout.TryPlace(furniture, placed.cellA, placed.cellB, placed.facing);
                    }
                }

                foreach (var placed in roomSave.wallItems)
                {
                    var wallItem = WallCatalog.All.FirstOrDefault(candidate => candidate.Id == placed.item);

                    if (wallItem != null)
                    {
                        instance.Layout.TryPlace(wallItem, (WallSide)placed.wall, placed.cell);
                    }
                }
            }

            foreach (var count in save.furniture)
            {
                _furniture[count.id] = count.count;
            }

            foreach (var count in save.wallItems)
            {
                _wallItems[count.id] = count.count;
            }

            foreach (var finish in finishes.Where(finish => save.finishes.Contains(finish.Key)))
            {
                _finishes.Add(finish);
            }

            Hub = _rooms.FirstOrDefault(room => room.Id == save.hubId) ?? _rooms.First();
            ActiveInstance = _rooms.FirstOrDefault(room => room.Id == save.activeId && room.IsPlaced) ?? Hub;
            _nextRoomId = save.nextRoomId;
        }

        private static void ApplySaved(RoomInstance instance, RoomFinish finish)
        {
            if (finish != null)
            {
                instance.Apply(finish);
            }
        }
    }
}
