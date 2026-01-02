import axiosClient from "./axiosClient";

const productApi = {
    getAll() {
        return axiosClient.get('/products');
    },
    getById(id) {
        return axiosClient.get(`/products/${id}`);
    },
    create(data) {
        return axiosClient.post('/products', data);
    }
};

export default productApi;