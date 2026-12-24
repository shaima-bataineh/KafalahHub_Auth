export interface NeedCategory {
    id:number;
    name:string;
    description: string | null;
    imageUrl: string | null;
}

export interface CreateNeedCategoryRequest{
    name: string;
    description: string | null;
}

export interface UpdateNeedCategoryRequest{
    name: string;
    description: string | null;
}