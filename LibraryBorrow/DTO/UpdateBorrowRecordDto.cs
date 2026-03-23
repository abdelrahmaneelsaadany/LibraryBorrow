namespace LibraryBorrow.DTO
{
    public class UpdateBorrowRecordDto
    {
        // هنا انا بحدث  الوقت بس 
        public DateTime DueDate { get; set; }  // ممكن تطول الفتره 
        public DateTime? ReturnDate { get; set; } // ممكن تغير تاريخ العوده بتاع الكتاب 

    }
}
