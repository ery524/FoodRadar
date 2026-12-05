window.foodRadar = {
    getLocation: () => new Promise(resolve => {
        if (!navigator.geolocation) {
            resolve(null);
            return;
        }

        navigator.geolocation.getCurrentPosition(
            ({ coords }) => resolve(`${coords.latitude.toFixed(3)}, ${coords.longitude.toFixed(3)}`),
            () => resolve(null),
            { enableHighAccuracy: false, timeout: 8000, maximumAge: 60000 }
        );
    })
};
