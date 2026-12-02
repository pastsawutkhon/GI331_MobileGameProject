namespace Solution
{
    public sealed class DrainCoverDropTarget : InventoryDropTarget
    {
        public Scene6Controller Story { private get; set; }

        public override bool TryUse(InventoryUI inventory, int slotIndex)
        {
            return Story && Story.TryOpenDrain(inventory, slotIndex);
        }
    }
}
