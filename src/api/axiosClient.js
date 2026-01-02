import axios from 'axios';

const axiosClient = axios.create({
    baseURL: 'https://localhost:7000/api', // <--- SỬA PORT CỦA BẠN Ở ĐÂY
    headers: {
        'Content-Type': 'application/json',
    },
});

export default axiosClient;