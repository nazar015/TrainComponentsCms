interface Item {
    id: number;
    title: string;
    quantity: number | null;
    createdOn: Date;
    updatedOn: Date;
    comment: string;
    ruleId: number;
}